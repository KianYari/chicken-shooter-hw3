using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ChickenShooter.Tests
{
    public class GameplayTests
    {
        const string TestSave = "savegame_test.json";

        Keyboard keyboard;

        static PlayerStats Stats => GameManager.Instance.Stats;
        static GameObject Player => Object.FindAnyObjectByType<PlayerHealth>().gameObject;
        static RoundManager Rounds => Object.FindAnyObjectByType<RoundManager>();

        [SetUp]
        public void SetUp()
        {
            // Batch mode has no focused window, so input must be accepted anyway.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard = InputSystem.AddDevice<Keyboard>();
            SaveSystem.FileName = TestSave;
            SaveSystem.Delete();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            if (GameManager.Instance != null) Object.DestroyImmediate(GameManager.Instance.gameObject);
            SaveSystem.Delete();
            SaveSystem.FileName = "savegame.json";
        }

        static IEnumerator Load(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return null;
        }

        void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        // Removes every enemy, so only what a test spawns is on screen.
        static void StopRounds()
        {
            Rounds.StopAllCoroutines();
            ClearHazards();
        }

        static void ClearHazards()
        {
            foreach (Hazard hazard in Hazard.Active.ToArray()) hazard.HitByBomb();
        }

        static SaveData ReadSave()
        {
            Assert.IsTrue(SaveSystem.TryRead(out SaveData data), "save file");
            return data;
        }

        IEnumerator ContinueFrom(SaveData data)
        {
            SaveSystem.Write(data);
            yield return Load("MainMenu");
            Button button = GameObject.Find("Continue").GetComponent<Button>();
            Assert.IsTrue(button.interactable);
            button.onClick.Invoke();
            yield return null;
            yield return null;
        }

        // Starts the last round of a level and clears its wave until the boss is there and can be hurt.
        IEnumerator ReachBoss(int level)
        {
            yield return ContinueFrom(new SaveData { levelIndex = level, roundIndex = new[] { 5, 7, 10 }[level - 1] });
            Player.GetComponent<Collider2D>().enabled = false;
            Time.timeScale = 8f;
            float deadline = Time.realtimeSinceStartup + 40f;
            while (Rounds.ActiveBoss == null && Time.realtimeSinceStartup < deadline)
            {
                ClearHazards();
                yield return null;
            }

            Assert.IsNotNull(Rounds.ActiveBoss, "boss");
            yield return new WaitUntil(() => !(Rounds.ActiveBoss.State is EnterState));
            Time.timeScale = 1f;
        }


        static T Prefab<T>(string name) where T : Component =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{name}.prefab").GetComponent<T>();

        [Test]
        public void ContentMatchesTheAssignment()
        {
            string[] scenes = EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToArray();
            CollectionAssert.AreEqual(new[] { "MainMenu", "Level1", "Level2", "Level3" }, scenes);

            LevelDataSO[] levels = scenes.Skip(1)
                .Select(n => AssetDatabase.LoadAssetAtPath<LevelDataSO>($"Assets/Data/Levels/{n}.asset")).ToArray();
            CollectionAssert.AreEqual(new[] { 5, 7, 10 }, levels.Select(l => l.rounds.Length).ToArray());

            foreach (LevelDataSO level in levels)
            {
                int asteroidRounds = level.rounds.Count(r => r.wave.type == WaveType.Asteroids);
                Assert.That(asteroidRounds, Is.InRange(1, 2), level.sceneName);
                Assert.AreNotEqual(WaveType.Asteroids, level.rounds[0].wave.type);
                foreach (RoundEntry round in level.rounds.Where(r => r.wave.type == WaveType.Chickens))
                {
                    WaveDataSO wave = round.wave;
                    Assert.AreEqual(0, wave.count % wave.columns, $"{wave.name} has an incomplete row");
                    Assert.That(wave.entryPath.Length, Is.GreaterThanOrEqualTo(2), wave.name);
                }
            }

            var chickens = levels.Select(l => l.rounds.First(r => r.wave.type == WaveType.Chickens).wave.chickenPrefab);
            Assert.AreEqual(3, chickens.Distinct().Count(), "each level needs its own chicken");
        }

        [Test]
        public void NoPrefabOrDataAssetHasAMissingReference()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (MonoBehaviour component in prefab.GetComponentsInChildren<MonoBehaviour>(true))
                    AssertAssigned(component, prefab.name);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/Data" }))
            {
                var data = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid));
                // A wave leaves the fields of the other wave type empty.
                if (data is WaveDataSO) continue;
                AssertAssigned(data, data.name);
            }
        }

        static void AssertAssigned(Object target, string owner)
        {
            var property = new SerializedObject(target).GetIterator();
            while (property.NextVisible(true))
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference && property.name != "m_Script")
                    Assert.IsNotNull(property.objectReferenceValue, $"{owner}: {target.GetType().Name}.{property.propertyPath}");
                if (property.isArray && property.propertyType == SerializedPropertyType.Generic)
                    Assert.That(property.arraySize, Is.GreaterThan(0), $"{owner}: {property.propertyPath} is empty");
            }
        }

        [UnityTest]
        public IEnumerator NewGameButtonStartsLevelOne()
        {
            yield return Load("MainMenu");
            GameObject.Find("New Game").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual("Level1", SceneManager.GetActiveScene().name);
            Assert.AreEqual(3, Stats.Lives);
            Assert.AreEqual(2, Stats.Missiles);
            Assert.AreEqual(1, Stats.PowerLevel);
        }

        [UnityTest]
        public IEnumerator ShipMovesWithBothKeySetsAndStaysOnScreen()
        {
            yield return Load("Level1");
            StopRounds();
            Time.timeScale = 4f;

            foreach (Key[] keys in new[] { new[] { Key.A, Key.S }, new[] { Key.RightArrow, Key.UpArrow } })
            {
                Vector3 start = Player.transform.position;
                Press(keys);
                yield return new WaitForSeconds(4f);
                Assert.AreNotEqual(start, Player.transform.position);

                Rect screen = ScreenBounds.World;
                Vector3 p = Player.transform.position;
                bool left = keys[0] == Key.A;
                Assert.AreEqual(left ? screen.xMin + 0.55f : screen.xMax - 0.55f, p.x, 0.01f);
                Assert.AreEqual(left ? screen.yMin + 0.6f : screen.yMax - 0.6f, p.y, 0.01f);
            }
        }

        [UnityTest]
        public IEnumerator EachPowerLevelFiresItsPattern()
        {
            yield return Load("Level1");
            StopRounds();

            for (int power = 1; power <= 3; power++)
            {
                foreach (Bullet old in Object.FindObjectsByType<Bullet>()) old.GetComponent<PooledObject>().Release();
                Press(Key.Space);
                yield return null;
                yield return null;
                Press();
                yield return null;
                Bullet[] volley = Object.FindObjectsByType<Bullet>();
                Assert.AreEqual(power, volley.Length, $"power {power}");
                Sprite expected = Player.GetComponent<PlayerWeapon>().Current.sprite;
                Assert.IsTrue(volley.All(b => b.GetComponent<SpriteRenderer>().sprite == expected));
                yield return new WaitForSeconds(0.3f);
                Stats.UpgradePower();
            }

            Assert.AreEqual(3, Stats.PowerLevel, "power is capped");
        }

        [UnityTest]
        public IEnumerator BulletsDestroyEggs()
        {
            yield return Load("Level1");
            StopRounds();
            EnemyProjectile egg = PoolManager.Instance.Spawn(Prefab<EnemyProjectile>("Egg"), Player.transform.position + Vector3.up * 4f, Quaternion.identity);
            egg.Launch(Vector2.down * 0.5f);
            Press(Key.Space);
            yield return new WaitForSeconds(0.8f);
            Assert.IsFalse(egg.IsAlive);
            Assert.AreEqual(3, Stats.Lives);
        }

        [UnityTest]
        public IEnumerator HitCostsALifeAndPowerThenProtectsTheShip()
        {
            yield return Load("Level1");
            StopRounds();
            Stats.UpgradePower();
            Stats.UpgradePower();

            for (int hit = 0; hit < 2; hit++)
            {
                PoolManager.Instance.Spawn(Prefab<EnemyProjectile>("Egg"), Player.transform.position, Quaternion.identity).Launch(Vector2.zero);
                yield return new WaitForSeconds(0.2f);
            }

            Assert.AreEqual(2, Stats.Lives, "second egg must be ignored while invincible");
            Assert.AreEqual(2, Stats.PowerLevel);
            Assert.IsTrue(Player.GetComponent<PlayerHealth>().Invincible);

            // The second egg is still on top of the ship and hurts when the protection ends.
            yield return new WaitForSeconds(2.2f);
            Assert.AreEqual(1, Stats.Lives);
            Assert.AreEqual(1, Stats.PowerLevel);
        }

        [UnityTest]
        public IEnumerator GiftBoxUpgradesTheWeapon()
        {
            yield return Load("Level1");
            StopRounds();
            PoolManager.Instance.Spawn(Prefab<GiftBox>("GiftBox"), Player.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(2, Stats.PowerLevel);
        }

        [UnityTest]
        public IEnumerator MissileKeyClearsTheScreen()
        {
            yield return Load("Level1");
            Time.timeScale = 4f;
            yield return new WaitForSeconds(7f);
            Assert.That(Hazard.Active.Count, Is.GreaterThan(10));
            Rounds.StopAllCoroutines();

            Press(Key.X);
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(0, Hazard.Active.Count);
            Assert.AreEqual(1, Stats.Missiles);
        }

        [UnityTest]
        public IEnumerator ChickensEnterDropEggsAndDive()
        {
            yield return Load("Level3");
            Time.timeScale = 4f;
            bool formed = false, dived = false, egg = false;

            for (float t = 0f; t < 30f; t += Time.deltaTime)
            {
                // Keep the ship alive while watching.
                if (Stats.Lives < 3) Stats.Reset();
                foreach (Chicken c in Object.FindObjectsByType<Chicken>())
                {
                    formed |= c.CurrentState == Chicken.State.InFormation;
                    dived |= c.CurrentState == Chicken.State.Diving;
                }
                egg |= Object.FindAnyObjectByType<EnemyProjectile>() != null;
                if (formed && dived && egg) break;
                yield return null;
            }

            Assert.IsTrue(formed, "formation");
            Assert.IsTrue(dived, "dive");
            Assert.IsTrue(egg, "egg");
        }

        [UnityTest]
        public IEnumerator NarrowWindowKeepsTheFlockOnScreen()
        {
            yield return Load("Level3");
            Camera.main.aspect = 0.75f;
            Player.GetComponent<Collider2D>().enabled = false;
            Time.timeScale = 4f;
            yield return new WaitForSeconds(12f);

            Chicken[] settled = Object.FindObjectsByType<Chicken>()
                .Where(c => c.CurrentState == Chicken.State.InFormation).ToArray();
            Assert.That(settled.Length, Is.GreaterThan(10));
            Rect screen = ScreenBounds.World;
            foreach (Chicken chicken in settled)
                Assert.That(chicken.transform.position.x, Is.InRange(screen.xMin, screen.xMax));
        }

        [UnityTest]
        public IEnumerator ClearingAllRoundsWalksThroughTheLevelsAndKeepsStats()
        {
            yield return Load("MainMenu");
            GameManager.Instance.StartNewGame();
            yield return null;
            yield return null;
            Stats.UpgradePower();
            Time.timeScale = 20f;

            int rounds = 0;
            foreach (string level in new[] { "Level1", "Level2", "Level3" })
            {
                Assert.AreEqual(level, SceneManager.GetActiveScene().name);
                Assert.AreEqual(2, Stats.PowerLevel, "weapon level survives the scene change");
                int score = Stats.Score;
                Rounds.RoundStarted += (round, total) => rounds++;
                // The first event fired while the scene loaded, before this subscription.
                bool won = false;
                Rounds.GameWon += () => won = true;
                float deadline = Time.realtimeSinceStartup + 60f;
                while (!won && SceneManager.GetActiveScene().name == level && Time.realtimeSinceStartup < deadline)
                {
                    Player.GetComponent<Collider2D>().enabled = false;
                    ClearHazards();
                    yield return null;
                }
                yield return null;
                Assert.That(Stats.Score, Is.GreaterThan(score));
            }

            Assert.IsNotNull(GameObject.Find("VictoryPanel"), "victory screen");
            Assert.IsFalse(System.IO.File.Exists(SaveSystem.FilePath), "victory resets the save");
            Assert.AreEqual(5 + 7 + 10 - 3, rounds);
        }

        [UnityTest]
        public IEnumerator LosingAllLivesShowsGameOverAndRetryRestartsTheLevel()
        {
            yield return Load("Level2");
            Stats.TakeHit();
            Stats.TakeHit();
            Stats.TryUseMissile();
            Stats.TakeHit();
            yield return null;

            Button retry = GameObject.Find("Retry")?.GetComponent<Button>();
            Assert.IsNotNull(retry, "game over panel");
            retry.onClick.Invoke();
            yield return null;
            yield return null;

            Assert.AreEqual("Level2", SceneManager.GetActiveScene().name);
            Assert.AreEqual(3, Stats.Lives);
            Assert.AreEqual(2, Stats.Missiles);
            Assert.AreEqual(1, Rounds.CurrentRound);
            Assert.AreEqual(1, Object.FindObjectsByType<GameManager>().Length);
        }

        [UnityTest]
        public IEnumerator ContinueIsOnlyEnabledWithAReadableSave()
        {
            yield return Load("MainMenu");
            Assert.IsFalse(GameObject.Find("Continue").GetComponent<Button>().interactable, "no save");

            System.IO.File.WriteAllText(SaveSystem.FilePath, "{ broken");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("unreadable save"));
            yield return Load("MainMenu");
            Assert.IsFalse(GameObject.Find("Continue").GetComponent<Button>().interactable, "broken save");
        }

        [UnityTest]
        public IEnumerator EveryNewRoundSavesAllValues()
        {
            yield return Load("MainMenu");
            GameManager.Instance.StartNewGame();
            yield return null;
            yield return null;
            Assert.AreEqual(1, ReadSave().roundIndex);

            Stats.UpgradePower();
            Stats.AddFood(4);
            Stats.TryUseMissile();
            Stats.TakeHit();
            Player.GetComponent<Collider2D>().enabled = false;
            Time.timeScale = 8f;
            while (Rounds.CurrentRound < 2)
            {
                ClearHazards();
                yield return null;
            }

            SaveData save = ReadSave();
            Assert.AreEqual(1, save.levelIndex);
            Assert.AreEqual(2, save.roundIndex);
            Assert.AreEqual(Stats.Score, save.score);
            Assert.AreEqual(2, save.lives);
            Assert.AreEqual(1, save.missiles);
            Assert.AreEqual(Stats.PowerLevel, save.powerLevel);
            Assert.AreEqual(Stats.Food, save.food);
            string json = System.IO.File.ReadAllText(SaveSystem.FilePath);
            StringAssert.Contains("\"roundIndex\": 2", json);
        }

        [UnityTest]
        public IEnumerator ContinueRestoresTheStatsAndTheRound()
        {
            yield return ContinueFrom(new SaveData
            {
                levelIndex = 2, roundIndex = 5, score = 1234, lives = 2, missiles = 4, powerLevel = 3, food = 6,
            });

            Assert.AreEqual("Level2", SceneManager.GetActiveScene().name);
            Assert.AreEqual(5, Rounds.CurrentRound);
            Assert.AreEqual(1234, Stats.Score);
            Assert.AreEqual(2, Stats.Lives);
            Assert.AreEqual(4, Stats.Missiles);
            Assert.AreEqual(3, Stats.PowerLevel);
            Assert.AreEqual(6, Stats.Food);
            Assert.AreEqual("Level 2 - Round 5", GameObject.Find("Round").GetComponent<Text>().text);
        }

        [UnityTest]
        public IEnumerator DeathImmediatelyRewritesTheSaveToRoundOne()
        {
            yield return ContinueFrom(new SaveData
            {
                levelIndex = 2, roundIndex = 5, score = 900, levelStartScore = 500, lives = 1, missiles = 0, food = 7,
            });

            Stats.TakeHit();
            SaveData save = ReadSave();
            Assert.AreEqual(2, save.levelIndex);
            Assert.AreEqual(1, save.roundIndex);
            Assert.AreEqual(3, save.lives);
            Assert.AreEqual(2, save.missiles);
            Assert.AreEqual(1, save.powerLevel);
            Assert.AreEqual(0, save.food);
            Assert.AreEqual(500, save.score);

            yield return null;
            GameObject.Find("Retry").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual(1, Rounds.CurrentRound);
            Assert.AreEqual(500, Stats.Score);
        }

        [UnityTest]
        public IEnumerator ClearingALevelSavesTheStartOfTheNextOne()
        {
            yield return ReachBoss(1);
            bool completed = false;
            Rounds.LevelCompleted += _ => completed = true;
            while (!completed)
            {
                Rounds.ActiveBoss.HitByBomb();
                yield return null;
            }

            SaveData save = ReadSave();
            Assert.AreEqual(2, save.levelIndex);
            Assert.AreEqual(1, save.roundIndex);
            Assert.AreEqual(0, Hazard.Active.Count, "nothing is left of the boss fight");
        }

        [Test]
        public void EveryBossHasThreeAttacksBeforeItIsEnraged()
        {
            foreach (string name in new[] { "Boss_Giant", "Boss_Mecha", "Boss_Emperor" })
            {
                var boss = AssetDatabase.LoadAssetAtPath<BossDataSO>($"Assets/Data/Bosses/{name}.asset");
                Assert.That(boss.attacks.Distinct().Count(), Is.GreaterThanOrEqualTo(3), name);
                Assert.AreEqual(0.3f, boss.enrageThreshold, 0.001f, name);
            }
        }

        [UnityTest]
        public IEnumerator FoodCaughtAfterTheBossFallsIsSaved()
        {
            yield return ReachBoss(1);
            bool completed = false;
            Rounds.LevelCompleted += _ => completed = true;
            while (!completed)
            {
                Rounds.ActiveBoss.HitByBomb();
                yield return null;
            }

            int food = Stats.Food;
            Player.GetComponent<Collider2D>().enabled = true;
            PoolManager.Instance.Spawn(Prefab<FoodPickup>("Drumstick"), Player.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.2f);
            Assert.AreNotEqual(food, Stats.Food);
            Assert.AreEqual(2, ReadSave().levelIndex);
            Assert.AreEqual(Stats.Food, ReadSave().food);
            Assert.AreEqual(Stats.Score, ReadSave().score);
        }

        [UnityTest]
        public IEnumerator MissileFiredAfterTheBossFallsStaysSpent()
        {
            yield return ReachBoss(1);
            bool completed = false;
            Rounds.LevelCompleted += _ => completed = true;
            while (!completed)
            {
                Rounds.ActiveBoss.TakeDamage(Rounds.ActiveBoss.MaxHealth);
                yield return null;
            }

            Assert.AreEqual(2, ReadSave().missiles);
            Press(Key.X);
            yield return null;
            yield return null;
            Assert.AreEqual(1, Stats.Missiles);
            Assert.AreEqual(1, ReadSave().missiles);
            Assert.AreEqual(2, ReadSave().levelIndex);
        }

        [UnityTest]
        public IEnumerator FoodFillsTheBarAndAFullBarGivesAMissile()
        {
            yield return Load("Level1");
            StopRounds();

            PoolManager.Instance.Spawn(Prefab<FoodPickup>("Burger"), Player.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(2, Stats.Food);
            Assert.That(Stats.Score, Is.GreaterThan(0));

            Stats.AddFood(PlayerStats.FoodGoal - 3);
            Assert.AreEqual(2, Stats.Missiles);
            PoolManager.Instance.Spawn(Prefab<FoodPickup>("Drumstick"), Player.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(0, Stats.Food);
            Assert.AreEqual(3, Stats.Missiles);
        }

        [UnityTest]
        public IEnumerator MissileOnlyWoundsTheBossButClearsEverythingElse()
        {
            yield return ReachBoss(1);
            Boss boss = Rounds.ActiveBoss;
            float before = boss.Health;
            EnemyProjectile egg = PoolManager.Instance.Spawn(Prefab<EnemyProjectile>("Egg"), new Vector3(-5f, 0f), Quaternion.identity);
            egg.Launch(Vector2.zero);

            Press(Key.X);
            yield return new WaitUntil(() => Object.FindAnyObjectByType<Missile>() != null);
            yield return new WaitWhile(() => Object.FindAnyObjectByType<Missile>() != null);

            Assert.IsTrue(boss.IsAlive);
            Assert.IsFalse(egg.IsAlive);
            Assert.AreEqual(before - boss.MaxHealth * 0.18f, boss.Health, 0.01f);
            Assert.That(CameraShake.Instance.Strength, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator BossGoesThroughItsPhasesAndCallsHelpWhenEnraged()
        {
            yield return ReachBoss(1);
            Boss boss = Rounds.ActiveBoss;
            var seen = new HashSet<System.Type>();
            Time.timeScale = 4f;
            for (float t = 0f; t < 40f && seen.Count < 3; t += Time.deltaTime)
            {
                seen.Add(boss.State.GetType());
                yield return null;
            }

            CollectionAssert.AreEquivalent(new[] { typeof(EggStormState), typeof(ChargeState), typeof(FeatherNovaState) }, seen);

            boss.TakeDamage(boss.Health - boss.MaxHealth * 0.31f);
            Assert.IsFalse(boss.Enraged);
            boss.TakeDamage(boss.MaxHealth * 0.02f);
            Assert.IsInstanceOf<EnragedState>(boss.State);
            yield return new WaitForSeconds(3f);
            Assert.That(Object.FindObjectsByType<Chicken>().Length, Is.GreaterThan(0), "minions");

            RectTransform bar = GameObject.Find("BossBar").transform.Find("Fill").GetComponent<RectTransform>();
            Assert.AreEqual(boss.HealthFraction, bar.anchorMax.x, 0.001f);

            // A missile takes the minions but not the boss.
            Stats.Reset();
            Press(Key.X);
            yield return new WaitUntil(() => Object.FindAnyObjectByType<Missile>() != null);
            yield return new WaitWhile(() => Object.FindAnyObjectByType<Missile>() != null);
            Assert.AreEqual(0, Object.FindObjectsByType<Chicken>().Length);
            Assert.IsTrue(boss.IsAlive);
        }

        [UnityTest]
        public IEnumerator LaterBossesUseTheFeatherNova()
        {
            foreach (int level in new[] { 2, 3 })
            {
                yield return ReachBoss(level);
                bool nova = false;
                Time.timeScale = 4f;
                for (float t = 0f; t < 40f && !nova; t += Time.deltaTime)
                {
                    nova |= Rounds.ActiveBoss.State is FeatherNovaState;
                    yield return null;
                }

                Assert.IsTrue(nova, $"level {level}");
                Time.timeScale = 1f;
                Object.DestroyImmediate(GameManager.Instance.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator PauseFreezesTheGameAndOffersOnlyResumeAndExit()
        {
            yield return Load("Level1");
            Press(Key.Escape);
            yield return null;
            yield return null;
            Assert.AreEqual(0f, Time.timeScale);
            GameObject panel = GameObject.Find("PausePanel");
            CollectionAssert.AreEquivalent(new[] { "Resume", "Exit To Menu" },
                panel.GetComponentsInChildren<Button>().Select(b => b.name).ToArray());

            Press(Key.X);
            yield return null;
            yield return null;
            Press();
            yield return null;
            Assert.AreEqual(2, Stats.Missiles, "no missile while paused");

            Press(Key.Escape);
            yield return null;
            yield return null;
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsNull(GameObject.Find("PausePanel"));

            Press();
            yield return null;
            Press(Key.Escape);
            yield return null;
            yield return null;
            GameObject.Find("Exit To Menu").GetComponent<Button>().onClick.Invoke();
            yield return null;
            yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator VolumeSlidersChangeAndKeepTheVolume()
        {
            float music = PlayerPrefs.GetFloat("MusicVolume", 0.6f);
            float effects = PlayerPrefs.GetFloat("EffectsVolume", 0.8f);
            yield return Load("MainMenu");
            GameObject.Find("Music Slider").GetComponent<Slider>().value = 0.25f;
            GameObject.Find("Effects Slider").GetComponent<Slider>().value = 0.35f;
            Assert.AreEqual(0.25f, GameManager.Instance.Audio.MusicVolume, 0.001f);
            Assert.AreEqual(0.35f, GameManager.Instance.Audio.EffectsVolume, 0.001f);
            Assert.AreEqual("music_menu", GameManager.Instance.Audio.CurrentMusic.name);

            yield return Load("Level2");
            Assert.AreEqual("music_level2", GameManager.Instance.Audio.CurrentMusic.name);
            GameManager.Instance.Audio.MusicVolume = music;
            GameManager.Instance.Audio.EffectsVolume = effects;
        }
    }
}
