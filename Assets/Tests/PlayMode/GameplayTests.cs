using System.Collections;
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
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            InputSystem.RemoveDevice(keyboard);
            if (GameManager.Instance != null) Object.DestroyImmediate(GameManager.Instance.gameObject);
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
            for (int i = Hazard.Active.Count - 1; i >= 0; i--) Hazard.Active[i].HitByBomb();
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
            Egg egg = PoolManager.Instance.Spawn(Prefab<Egg>("Egg"), Player.transform.position + Vector3.up * 4f, Quaternion.identity);
            egg.Drop(0.5f);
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
                PoolManager.Instance.Spawn(Prefab<Egg>("Egg"), Player.transform.position, Quaternion.identity).Drop(0f);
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
                egg |= Object.FindAnyObjectByType<Egg>() != null;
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
                float deadline = Time.realtimeSinceStartup + 60f;
                while (SceneManager.GetActiveScene().name == level && Time.realtimeSinceStartup < deadline)
                {
                    Player.GetComponent<Collider2D>().enabled = false;
                    for (int i = Hazard.Active.Count - 1; i >= 0; i--) Hazard.Active[i].HitByBomb();
                    yield return null;
                }
                yield return null;
                Assert.That(Stats.Score, Is.GreaterThan(score));
            }

            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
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
    }
}
