using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ChickenShooter.EditorTools
{
    class Prefabs
    {
        public Chicken basicChicken;
        public Chicken armoredChicken;
        public Chicken alienChicken;
        public Asteroid asteroid;
        public Bullet[] bullets;
        public Boss giantBoss;
        public Boss mechaBoss;
        public Boss emperorBoss;
    }

    static class PrefabFactory
    {
        const string Folder = "Assets/Prefabs";

        static Material flashMaterial;

        public static Prefabs Build()
        {
            AssetUtil.Folder(Folder);
            AssetUtil.Folder(Folder + "/Effects");
            AssetUtil.Folder("Assets/Art/Materials");

            Material dots = Material("Particle", "Universal Render Pipeline/2D/Sprite-Unlit-Default", "dot", Color.white, 0f);
            Material feathers = Material("FeatherParticle", "Universal Render Pipeline/2D/Sprite-Unlit-Default", "feather", Color.white, 0f);
            Material glow = Material("Glow", "ChickenShooter/SpriteFX", null, new Color(2.2f, 2.2f, 2.2f, 1f), 0f);
            Material fire = Material("FireGlow", "ChickenShooter/SpriteFX", "dot", new Color(2f, 1.6f, 1.2f, 1f), 0f);
            flashMaterial = Material("Flash", "ChickenShooter/SpriteFX", null, Color.white, 1f);

            PooledEffect explosion = Effect(new Burst("Explosion", dots, new Color(1f, 0.55f, 0.1f), 30, 5f, 0.35f, 0.7f)
                { sound = "explosion_small", shake = 0.1f });
            PooledEffect blast = Effect(new Burst("MissileBlast", fire, new Color(1f, 0.7f, 0.35f), 220, 18f, 0.8f, 0.9f)
                { sound = "explosion_big", shake = 0.5f });
            PooledEffect bossBlast = Effect(new Burst("BossExplosion", fire, new Color(1f, 0.6f, 0.2f), 260, 10f, 0.9f, 1.6f)
                { sound = "explosion_big", shake = 0.6f });
            PooledEffect shipBlast = Effect(new Burst("ShipExplosion", fire, new Color(1f, 0.5f, 0.2f), 90, 7f, 0.5f, 1.1f)
                { sound = "explosion_big", shake = 0.4f });
            PooledEffect shipHit = Effect(new Burst("ShipHit", fire, new Color(1f, 0.35f, 0.25f), 28, 5f, 0.3f, 0.5f)
                { sound = "hit", shake = 0.3f });
            PooledEffect eggSplat = Effect(new Burst("EggSplat", dots, new Color(1f, 0.82f, 0.15f), 16, 2.8f, 0.24f, 0.55f)
                { sound = "egg_crack", gravity = 0.8f });
            PooledEffect whiteFeathers = Effect(new Burst("FeathersWhite", feathers, Color.white, 16, 3.5f, 0.42f, 1f)
                { sound = "cluck_death", gravity = 0.35f, spin = true });
            PooledEffect steelFeathers = Effect(new Burst("FeathersSteel", feathers, new Color(0.65f, 0.75f, 0.95f), 18, 4.2f, 0.38f, 0.9f)
                { sound = "cluck_death", gravity = 0.55f, spin = true });
            PooledEffect alienFeathers = Effect(new Burst("FeathersAlien", feathers, new Color(0.35f, 1f, 0.7f), 20, 4.5f, 0.4f, 0.9f)
                { sound = "cluck_death", gravity = 0.2f, spin = true });
            PooledEffect featherBreak = Effect(new Burst("FeatherBreak", dots, new Color(1f, 0.4f, 0.75f), 10, 3f, 0.2f, 0.4f)
                { sound = "egg_crack" });

            EnemyProjectile egg = Projectile("Egg", "egg", 0.16f, 5, eggSplat, false, true, null);
            EnemyProjectile energyFeather = Projectile("EnergyFeather", "feather_energy", 0.16f, 10, featherBreak, true, false, glow);

            GiftBox gift = PickupPrefab<GiftBox>("GiftBox", "gift", 0.9f, 0f, 50, "pickup_gift");
            FoodPickup drumstick = PickupPrefab<FoodPickup>("Drumstick", "drumstick", 1f, 90f, 30, "pickup_food");
            FoodPickup burger = PickupPrefab<FoodPickup>("Burger", "burger", 1f, 0f, 60, "pickup_food");
            AssetUtil.Set(burger, "foodValue", 2);
            FoodPickup[] food = { drumstick, burger };

            Shockwave shockwave = Save<Shockwave>(Sprite("Shockwave", "ring", 1f, 7, glow), go => go.AddComponent<Shockwave>());

            var prefabs = new Prefabs
            {
                basicChicken = ChickenPrefab("ChickenBasic", "chicken_basic", 100, whiteFeathers, egg, gift, food),
                armoredChicken = ChickenPrefab("ChickenArmored", "chicken_armored", 150, steelFeathers, egg, gift, food),
                alienChicken = ChickenPrefab("ChickenAlien", "chicken_alien", 200, alienFeathers, egg, gift, food),
                asteroid = Hazard<Asteroid>("Asteroid", "asteroid", 0.5f, 1f, 80, explosion),
                bullets = new[]
                {
                    BulletPrefab("LaserBlue", "laser_blue", glow),
                    BulletPrefab("LaserGreen", "laser_green", glow),
                    BulletPrefab("LaserPink", "laser_pink", glow),
                },
            };
            AddFlash(prefabs.asteroid);

            prefabs.giantBoss = BossPrefab("BossGiant", "boss_giant", 2000, bossBlast, egg, energyFeather, shockwave);
            prefabs.mechaBoss = BossPrefab("BossMecha", "boss_mecha", 3500, bossBlast, egg, energyFeather, shockwave);
            prefabs.emperorBoss = BossPrefab("BossEmperor", "boss_emperor", 6000, bossBlast, egg, energyFeather, shockwave);

            Missile missile = Save<Missile>(Body("Missile", "missile", 1f, 4), go =>
            {
                var component = go.AddComponent<Missile>();
                AssetUtil.Set(component, "explosionPrefab", blast);
                AssetUtil.Set(component, "shockwavePrefab", shockwave);
            });

            PlayerPrefab(missile, shipBlast, shipHit, fire);
            GameManagerPrefab();
            return prefabs;
        }

        static void PlayerPrefab(Missile missile, PooledEffect explosion, PooledEffect hit, Material fire)
        {
            Save<Transform>(Body("Player", "ship", 0.85f, 5), go =>
            {
                Circle(go, 0.42f);
                // A sleeping body gets no trigger stay events, which the end of the invincibility relies on.
                go.GetComponent<Rigidbody2D>().sleepMode = RigidbodySleepMode2D.NeverSleep;

                var muzzle = new GameObject("Muzzle").transform;
                muzzle.SetParent(go.transform, false);
                muzzle.localPosition = new Vector3(0f, 0.85f, 0f);
                Exhaust(go.transform, fire);

                var input = go.AddComponent<PlayerInputReader>();
                AssetUtil.Set(input, "actions",
                    AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/PlayerControls.inputactions"));
                AssetUtil.Set(go.AddComponent<PlayerController>(), "halfSize", new Vector2(0.55f, 0.6f));
                AssetUtil.Set(go.AddComponent<PlayerWeapon>(), "muzzle", muzzle);
                var launcher = go.AddComponent<PlayerMissileLauncher>();
                AssetUtil.Set(launcher, "missilePrefab", missile);
                AssetUtil.Set(launcher, "launchSound", AssetUtil.Audio("missile_launch"));
                var health = go.AddComponent<PlayerHealth>();
                AssetUtil.Set(health, "body", go.GetComponent<SpriteRenderer>());
                AssetUtil.Set(health, "explosionPrefab", explosion);
                AssetUtil.Set(health, "hitPrefab", hit);
            });
        }

        // Flames that stream out of the back of the ship.
        static void Exhaust(Transform ship, Material material)
        {
            var go = new GameObject("Exhaust");
            go.transform.SetParent(ship, false);
            go.transform.localPosition = new Vector3(0f, -0.65f, 0f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            var particles = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.38f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.75f, 0.25f), new Color(1f, 0.35f, 0.1f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 70f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 9f;
            shape.radius = 0.08f;

            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.15f));

            Fade(particles);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = 4;
        }

        static void GameManagerPrefab()
        {
            Save<Transform>(new GameObject("GameManager"), go =>
            {
                AudioSource music = go.AddComponent<AudioSource>();
                AudioSource effects = go.AddComponent<AudioSource>();
                music.playOnAwake = effects.playOnAwake = false;
                music.loop = true;

                var audio = go.AddComponent<AudioManager>();
                AssetUtil.Set(audio, "music", music);
                AssetUtil.Set(audio, "effects", effects);
                AssetUtil.Set(go.AddComponent<GameManager>(), "audioManager", audio);
            });
        }

        static Boss BossPrefab(string name, string sprite, int score, PooledEffect effect, EnemyProjectile egg,
            EnemyProjectile feather, Shockwave shockwave)
        {
            Boss boss = Hazard<Boss>(name, sprite, 1.25f, 0.95f, score, effect);
            AssetUtil.Set(boss, "eggPrefab", egg);
            AssetUtil.Set(boss, "featherPrefab", feather);
            AssetUtil.Set(boss, "shockwavePrefab", shockwave);
            AssetUtil.Set(boss, "attackSound", AssetUtil.Audio("boss_attack"));
            AssetUtil.Set(boss, "enrageSound", AssetUtil.Audio("boss_roar"));
            AddFlash(boss);
            return boss;
        }

        // Adds the white damage flash to a saved prefab.
        static void AddFlash(Component prefab)
        {
            // Writes the fields assigned so far, otherwise reloading the prefab would drop them.
            PrefabUtility.SavePrefabAsset(prefab.gameObject);
            string path = AssetDatabase.GetAssetPath(prefab.gameObject);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            AssetUtil.Set(root.AddComponent<DamageFlash>(), "flashMaterial", flashMaterial);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        static EnemyProjectile Projectile(string name, string sprite, float radius, int score, PooledEffect effect,
            bool faceVelocity, bool breaksAtBottom, Material material)
        {
            return Save<EnemyProjectile>(Body(name, sprite, 1f, 3), go =>
            {
                if (material != null) go.GetComponent<SpriteRenderer>().sharedMaterial = material;
                Circle(go, radius);
                var projectile = go.AddComponent<EnemyProjectile>();
                AssetUtil.Set(projectile, "scoreValue", score);
                AssetUtil.Set(projectile, "deathEffect", effect);
                AssetUtil.Set(projectile, "faceVelocity", faceVelocity);
                AssetUtil.Set(projectile, "breaksAtBottom", breaksAtBottom);
            });
        }

        static T PickupPrefab<T>(string name, string sprite, float scale, float spin, int score, string sound)
            where T : Pickup
        {
            return Save<T>(Body(name, sprite, scale, 1), go =>
            {
                Circle(go, 0.34f);
                var pickup = go.AddComponent<T>();
                AssetUtil.Set(pickup, "spin", spin);
                AssetUtil.Set(pickup, "scoreValue", score);
                AssetUtil.Set(pickup, "collectSound", AssetUtil.Audio(sound));
            });
        }

        static Chicken ChickenPrefab(string name, string sprite, int score, PooledEffect effect, EnemyProjectile egg,
            GiftBox gift, FoodPickup[] food)
        {
            Chicken chicken = Hazard<Chicken>(name, sprite, 0.45f, 0.82f, score, effect);
            AssetUtil.Set(chicken, "eggPrefab", egg);
            AssetUtil.Set(chicken, "giftPrefab", gift);
            AssetUtil.Set(chicken, "foodPrefabs", System.Array.ConvertAll(food, f => (Object)f));
            AssetUtil.Set(chicken, "layEggSound", AssetUtil.Audio("cluck_lay"));
            AddFlash(chicken);
            return chicken;
        }

        static T Hazard<T>(string name, string sprite, float radius, float scale, int score, PooledEffect effect)
            where T : ChickenShooter.Hazard
        {
            return Save<T>(Body(name, sprite, scale, 2), go =>
            {
                Circle(go, radius);
                var hazard = go.AddComponent<T>();
                AssetUtil.Set(hazard, "scoreValue", score);
                AssetUtil.Set(hazard, "deathEffect", effect);
            });
        }

        static Bullet BulletPrefab(string name, string sprite, Material material)
        {
            return Save<Bullet>(Body(name, sprite, 1f, 1), go =>
            {
                go.GetComponent<SpriteRenderer>().sharedMaterial = material;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(0.14f, 0.45f);
                box.isTrigger = true;
                go.AddComponent<Bullet>();
            });
        }

        // A sprite with a kinematic body, ready for trigger contacts.
        static GameObject Body(string name, string sprite, float scale, int order)
        {
            GameObject go = Sprite(name, sprite, scale, order, null);
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
            return go;
        }

        static GameObject Sprite(string name, string sprite, float scale, int order, Material material)
        {
            var go = new GameObject(name);
            go.transform.localScale = Vector3.one * scale;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetUtil.Sprite(sprite);
            renderer.sortingOrder = order;
            if (material != null) renderer.sharedMaterial = material;
            return go;
        }

        static void Circle(GameObject go, float radius)
        {
            var circle = go.AddComponent<CircleCollider2D>();
            circle.radius = radius;
            circle.isTrigger = true;
        }

        static T Save<T>(GameObject go, System.Action<GameObject> setup) where T : Component
        {
            setup(go);
            bool isEffect = go.GetComponent<ParticleSystem>() != null || go.GetComponent<Shockwave>() != null;
            string folder = isEffect ? Folder + "/Effects" : Folder;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{folder}/{go.name}.prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<T>();
        }

        static Material Material(string name, string shader, string texture, Color color, float flash)
        {
            string path = $"Assets/Art/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = Shader.Find(shader);
            if (texture != null) material.mainTexture = AssetUtil.Sprite(texture).texture;
            if (shader == "ChickenShooter/SpriteFX")
            {
                material.SetColor("_Color", color);
                material.SetFloat("_Flash", flash);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        // Settings of one particle burst.
        class Burst
        {
            public readonly string name;
            public readonly Material material;
            public readonly Color color;
            public readonly int count;
            public readonly float speed;
            public readonly float size;
            public readonly float life;
            public string sound;
            public float shake;
            public float gravity;
            public bool spin;

            public Burst(string name, Material material, Color color, int count, float speed, float size, float life)
            {
                this.name = name;
                this.material = material;
                this.color = color;
                this.count = count;
                this.speed = speed;
                this.size = size;
                this.life = life;
            }
        }

        static PooledEffect Effect(Burst burst)
        {
            var go = new GameObject(burst.name);
            var particles = go.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 0.2f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(burst.life * 0.5f, burst.life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(burst.speed * 0.25f, burst.speed);
            main.startSize = new ParticleSystem.MinMaxCurve(burst.size * 0.5f, burst.size);
            main.startColor = burst.color;
            main.gravityModifier = burst.gravity;
            main.maxParticles = burst.count;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Callback;
            if (burst.spin) main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst.count) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            if (burst.spin)
            {
                ParticleSystem.RotationOverLifetimeModule rotation = particles.rotationOverLifetime;
                rotation.enabled = true;
                rotation.z = new ParticleSystem.MinMaxCurve(-4f, 4f);
            }

            Fade(particles);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = burst.material;
            renderer.sortingOrder = 6;

            return Save<PooledEffect>(go, g =>
            {
                var effect = g.AddComponent<PooledEffect>();
                if (burst.sound != null) AssetUtil.Set(effect, "sound", AssetUtil.Audio(burst.sound));
                AssetUtil.Set(effect, "shake", burst.shake);
            });
        }

        static void Fade(ParticleSystem particles)
        {
            ParticleSystem.ColorOverLifetimeModule fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
        }
    }
}
