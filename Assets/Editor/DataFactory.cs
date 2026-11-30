using UnityEngine;

namespace ChickenShooter.EditorTools
{
    class GameData
    {
        public LevelDataSO[] levels;
        public WeaponDataSO[] weapons;
    }

    // Creates the ScriptableObject assets: weapons, wave patterns and levels.
    static class DataFactory
    {
        const string Folder = "Assets/Data";

        public static GameData Build(Prefabs prefabs)
        {
            AssetUtil.Folder(Folder + "/Weapons");
            AssetUtil.Folder(Folder + "/Waves");
            AssetUtil.Folder(Folder + "/Levels");

            WeaponDataSO[] weapons =
            {
                Weapon("Weapon_Power1", "Single Laser", prefabs.bullets[0], 5f,
                    Shot(0f, 0f)),
                Weapon("Weapon_Power2", "Twin Laser", prefabs.bullets[1], 5f,
                    Shot(-0.28f, 0f), Shot(0.28f, 0f)),
                Weapon("Weapon_Power3", "Spread Laser", prefabs.bullets[2], 5.5f,
                    Shot(-0.2f, 12f), Shot(0f, 0f), Shot(0.2f, -12f)),
            };

            // Level 1: orderly grids of basic chickens.
            Vector2[] earthLeft = { new Vector2(-7f, 7.5f), new Vector2(-6f, 2f), new Vector2(-1f, -0.5f), new Vector2(3f, 2f) };
            Vector2[] earthTop = { new Vector2(-2f, 7.5f), new Vector2(-8f, 3f), new Vector2(-5f, 0f) };

            WaveDataSO grid = ChickenWave("Wave_L1_Grid", prefabs.basicChicken, FormationShape.Grid, 24, 8,
                new Vector2(1.5f, 1.15f), 2f, 6f, new Vector2(9f, 20f), 3f, 5.5f, 6f, 1.2f, earthLeft);
            WaveDataSO wideGrid = ChickenWave("Wave_L1_WideGrid", prefabs.basicChicken, FormationShape.Grid, 30, 10,
                new Vector2(1.35f, 1.15f), 2f, 6.5f, new Vector2(10f, 22f), 3.2f, 5f, 6.5f, 1.8f, earthTop);
            WaveDataSO smallRocks = AsteroidWave("Wave_L1_Asteroids", prefabs.asteroid, 28, 0.65f, 2f, new Vector2(2f, 3.5f));

            // Level 2: armored chickens in V formations, entering from the sides.
            Vector2[] beltSide = { new Vector2(-12f, 7f), new Vector2(-9f, 1f), new Vector2(-4f, -1.5f), new Vector2(-1f, 1.5f) };
            Vector2[] beltCross = { new Vector2(-8f, 7.5f), new Vector2(0f, 2f), new Vector2(7f, -0.5f), new Vector2(8f, 2.5f), new Vector2(3f, 3f) };

            WaveDataSO vee = ChickenWave("Wave_L2_V", prefabs.armoredChicken, FormationShape.V, 18, 9,
                new Vector2(1.4f, 1.15f), 4f, 7.5f, new Vector2(7f, 16f), 4f, 3.8f, 8f, 2f, beltSide);
            WaveDataSO tripleVee = ChickenWave("Wave_L2_TripleV", prefabs.armoredChicken, FormationShape.V, 27, 9,
                new Vector2(1.45f, 1.05f), 4f, 8f, new Vector2(9f, 19f), 4.2f, 3.4f, 8.5f, 2.2f, beltCross);
            WaveDataSO beltRocks = AsteroidWave("Wave_L2_Asteroids", prefabs.asteroid, 40, 0.5f, 3f, new Vector2(2.5f, 4.5f));

            // Level 3: alien chickens, packed tightly, looping entries and fast dives.
            Vector2[] loop = { new Vector2(-2f, 7.5f), new Vector2(-6f, 2.5f), new Vector2(-8.5f, -1.5f), new Vector2(-5f, -2.5f), new Vector2(-2.5f, 0f), new Vector2(-5f, 2f) };
            Vector2[] zigzag = { new Vector2(-11f, 6.8f), new Vector2(-3f, 4f), new Vector2(-8f, 1f), new Vector2(-1f, -1.5f), new Vector2(3f, 1f) };

            WaveDataSO swarm = ChickenWave("Wave_L3_Swarm", prefabs.alienChicken, FormationShape.Compact, 30, 10,
                new Vector2(1.15f, 0.95f), 6f, 9f, new Vector2(6f, 14f), 4.8f, 2.4f, 10f, 2.6f, loop);
            WaveDataSO armada = ChickenWave("Wave_L3_Armada", prefabs.alienChicken, FormationShape.Compact, 36, 12,
                new Vector2(1.15f, 0.95f), 6f, 9.5f, new Vector2(8f, 17f), 5f, 2.2f, 10.5f, 2.2f, zigzag);
            WaveDataSO deepRocks = AsteroidWave("Wave_L3_Asteroids", prefabs.asteroid, 50, 0.4f, 4f, new Vector2(3.5f, 6f));

            LevelDataSO[] levels =
            {
                Level("Level1", 1, "Earth Orbit", new Color(0.015f, 0.04f, 0.11f), new Color(0.85f, 0.92f, 1f), "planet_earth",
                    Round(grid), Round(wideGrid, 1f, 1.05f, 1.1f), Round(smallRocks),
                    Round(grid, 1.5f, 1.1f, 1.25f), Round(wideGrid, 1.5f, 1.15f, 1.35f)),
                Level("Level2", 2, "Asteroid Belt and Jupiter", new Color(0.09f, 0.05f, 0.03f), new Color(1f, 0.85f, 0.6f), "planet_jupiter",
                    Round(vee), Round(tripleVee), Round(vee, 1.25f, 1.1f, 1.15f), Round(beltRocks),
                    Round(tripleVee, 1.25f, 1.1f, 1.15f), Round(vee, 1.5f, 1.15f, 1.3f), Round(tripleVee, 1.5f, 1.2f, 1.35f)),
                Level("Level3", 3, "Deep Galaxy", new Color(0.05f, 0.01f, 0.08f), new Color(0.75f, 0.65f, 1f), "nebula",
                    Round(swarm), Round(armada), Round(swarm, 1.15f, 1.05f, 1.1f), Round(deepRocks),
                    Round(armada, 1.15f, 1.05f, 1.1f), Round(swarm, 1.3f, 1.1f, 1.2f), Round(deepRocks, 1.5f, 1.15f, 1.2f),
                    Round(armada, 1.3f, 1.1f, 1.2f), Round(swarm, 1.5f, 1.15f, 1.3f), Round(armada, 1.5f, 1.2f, 1.35f)),
            };

            return new GameData { levels = levels, weapons = weapons };
        }

        static WeaponDataSO.Shot Shot(float x, float angle) =>
            new WeaponDataSO.Shot { offset = new Vector2(x, 0f), angle = angle };

        static WeaponDataSO Weapon(string file, string name, Bullet bullet, float fireRate, params WeaponDataSO.Shot[] pattern)
        {
            var weapon = AssetUtil.Data<WeaponDataSO>($"{Folder}/Weapons/{file}.asset");
            weapon.weaponName = name;
            weapon.bulletPrefab = bullet;
            weapon.sprite = bullet.GetComponent<SpriteRenderer>().sprite;
            weapon.damage = 1f;
            weapon.bulletSpeed = 15f;
            weapon.fireRate = fireRate;
            weapon.pattern = pattern;
            UnityEditor.EditorUtility.SetDirty(weapon);
            return weapon;
        }

        static WaveDataSO ChickenWave(string file, Chicken prefab, FormationShape shape, int count, int columns,
            Vector2 spacing, float health, float moveSpeed, Vector2 eggInterval, float eggSpeed, float diveInterval,
            float diveSpeed, float sway, Vector2[] path)
        {
            var wave = AssetUtil.Data<WaveDataSO>($"{Folder}/Waves/{file}.asset");
            wave.type = WaveType.Chickens;
            wave.chickenPrefab = prefab;
            wave.shape = shape;
            wave.count = count;
            wave.columns = columns;
            wave.spacing = spacing;
            wave.health = health;
            wave.moveSpeed = moveSpeed;
            wave.eggInterval = eggInterval;
            wave.eggSpeed = eggSpeed;
            wave.diveInterval = diveInterval;
            wave.diveSpeed = diveSpeed;
            wave.swayAmplitude = sway;
            wave.entryPath = path;
            UnityEditor.EditorUtility.SetDirty(wave);
            return wave;
        }

        static WaveDataSO AsteroidWave(string file, Asteroid prefab, int count, float interval, float health, Vector2 speed)
        {
            var wave = AssetUtil.Data<WaveDataSO>($"{Folder}/Waves/{file}.asset");
            wave.type = WaveType.Asteroids;
            wave.asteroidPrefab = prefab;
            wave.asteroidCount = count;
            wave.asteroidInterval = interval;
            wave.asteroidHealth = health;
            wave.asteroidSpeed = speed;
            wave.entryPath = new Vector2[0];
            UnityEditor.EditorUtility.SetDirty(wave);
            return wave;
        }

        static RoundEntry Round(WaveDataSO wave, float health = 1f, float speed = 1f, float fireRate = 1f) =>
            new RoundEntry { wave = wave, healthMultiplier = health, speedMultiplier = speed, fireRateMultiplier = fireRate };

        static LevelDataSO Level(string scene, int number, string title, Color background, Color stars, string backdrop,
            params RoundEntry[] rounds)
        {
            var level = AssetUtil.Data<LevelDataSO>($"{Folder}/Levels/{scene}.asset");
            level.levelNumber = number;
            level.sceneName = scene;
            level.title = title;
            level.backgroundColor = background;
            level.starColor = stars;
            level.backdrop = AssetUtil.Sprite(backdrop);
            level.rounds = rounds;
            UnityEditor.EditorUtility.SetDirty(level);
            return level;
        }
    }
}
