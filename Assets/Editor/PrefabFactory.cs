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
    }

    static class PrefabFactory
    {
        const string Folder = "Assets/Prefabs";

        public static Prefabs Build()
        {
            AssetUtil.Folder(Folder);
            AssetUtil.Folder(Folder + "/Effects");
            AssetUtil.Folder("Assets/Art/Materials");

            Material particle = ParticleMaterial();

            PooledEffect explosion = Effect("Explosion", particle, new Color(1f, 0.55f, 0.1f), 30, 5f, 0.35f, 0.7f);
            PooledEffect blast = Effect("MissileBlast", particle, new Color(1f, 0.8f, 0.4f), 220, 18f, 0.8f, 0.9f);
            PooledEffect eggSplat = Effect("EggSplat", particle, new Color(1f, 0.85f, 0.2f), 10, 2.5f, 0.18f, 0.4f);
            PooledEffect whiteFeathers = Effect("FeathersWhite", particle, Color.white, 18, 3.5f, 0.28f, 0.7f);
            PooledEffect steelSparks = Effect("SparksSteel", particle, new Color(0.7f, 0.8f, 1f), 20, 4.5f, 0.22f, 0.6f);
            PooledEffect alienBurst = Effect("BurstAlien", particle, new Color(0.35f, 1f, 0.7f), 22, 4.5f, 0.26f, 0.6f);

            Egg egg = Hazard<Egg>("Egg", "egg", 0.16f, 1f, 5, eggSplat);

            GiftBox gift = Save<GiftBox>(Body("GiftBox", "gift", 0.9f, 1), go =>
            {
                Circle(go, 0.34f);
                go.AddComponent<GiftBox>();
            });

            var prefabs = new Prefabs
            {
                basicChicken = ChickenPrefab("ChickenBasic", "chicken_basic", 100, whiteFeathers, egg, gift),
                armoredChicken = ChickenPrefab("ChickenArmored", "chicken_armored", 150, steelSparks, egg, gift),
                alienChicken = ChickenPrefab("ChickenAlien", "chicken_alien", 200, alienBurst, egg, gift),
                asteroid = Hazard<Asteroid>("Asteroid", "asteroid", 0.5f, 1f, 80, explosion),
                bullets = new[]
                {
                    BulletPrefab("LaserBlue", "laser_blue"),
                    BulletPrefab("LaserGreen", "laser_green"),
                    BulletPrefab("LaserPink", "laser_pink"),
                },
            };

            Missile missile = Save<Missile>(Body("Missile", "missile", 1f, 4), go =>
                AssetUtil.Set(go.AddComponent<Missile>(), "explosionPrefab", blast));

            PlayerPrefab(missile, explosion);
            Save<Transform>(new GameObject("GameManager"), go => go.AddComponent<GameManager>());
            return prefabs;
        }

        static void PlayerPrefab(Missile missile, PooledEffect explosion)
        {
            Save<Transform>(Body("Player", "ship", 0.85f, 5), go =>
            {
                Circle(go, 0.42f);
                // A sleeping body gets no trigger stay events, which the end of the invincibility relies on.
                go.GetComponent<Rigidbody2D>().sleepMode = RigidbodySleepMode2D.NeverSleep;

                var muzzle = new GameObject("Muzzle").transform;
                muzzle.SetParent(go.transform, false);
                muzzle.localPosition = new Vector3(0f, 0.85f, 0f);

                var input = go.AddComponent<PlayerInputReader>();
                AssetUtil.Set(input, "actions",
                    AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/PlayerControls.inputactions"));
                AssetUtil.Set(go.AddComponent<PlayerController>(), "halfSize", new Vector2(0.55f, 0.6f));
                AssetUtil.Set(go.AddComponent<PlayerWeapon>(), "muzzle", muzzle);
                AssetUtil.Set(go.AddComponent<PlayerMissileLauncher>(), "missilePrefab", missile);
                var health = go.AddComponent<PlayerHealth>();
                AssetUtil.Set(health, "body", go.GetComponent<SpriteRenderer>());
                AssetUtil.Set(health, "explosionPrefab", explosion);
            });
        }

        static Chicken ChickenPrefab(string name, string sprite, int score, PooledEffect effect, Egg egg, GiftBox gift)
        {
            Chicken chicken = Hazard<Chicken>(name, sprite, 0.45f, 0.82f, score, effect);
            AssetUtil.Set(chicken, "eggPrefab", egg);
            AssetUtil.Set(chicken, "giftPrefab", gift);
            return chicken;
        }

        static T Hazard<T>(string name, string sprite, float radius, float scale, int score, PooledEffect effect)
            where T : ChickenShooter.Hazard
        {
            return Save<T>(Body(name, sprite, scale, typeof(T) == typeof(Egg) ? 3 : 2), go =>
            {
                Circle(go, radius);
                var hazard = go.AddComponent<T>();
                AssetUtil.Set(hazard, "scoreValue", score);
                AssetUtil.Set(hazard, "deathEffect", effect);
            });
        }

        static Bullet BulletPrefab(string name, string sprite)
        {
            return Save<Bullet>(Body(name, sprite, 1f, 1), go =>
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(0.14f, 0.45f);
                box.isTrigger = true;
                go.AddComponent<Bullet>();
            });
        }

        // A sprite with a kinematic body, ready for trigger contacts.
        static GameObject Body(string name, string sprite, float scale, int order)
        {
            var go = new GameObject(name);
            go.transform.localScale = Vector3.one * scale;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = AssetUtil.Sprite(sprite);
            renderer.sortingOrder = order;
            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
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
            string folder = go.GetComponent<ParticleSystem>() != null ? Folder + "/Effects" : Folder;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{folder}/{go.name}.prefab");
            Object.DestroyImmediate(go);
            return prefab.GetComponent<T>();
        }

        static Material ParticleMaterial()
        {
            const string path = "Assets/Art/Materials/Particle.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.mainTexture = AssetUtil.Sprite("dot").texture;
            EditorUtility.SetDirty(material);
            return material;
        }

        static PooledEffect Effect(string name, Material material, Color color, int count, float speed, float size, float life)
        {
            var go = new GameObject(name);
            var particles = go.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.duration = 0.2f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.5f, life);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.25f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
            main.startColor = color;
            main.maxParticles = count;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.stopAction = ParticleSystemStopAction.Callback;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            ParticleSystem.ColorOverLifetimeModule fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = 6;

            return Save<PooledEffect>(go, g => g.AddComponent<PooledEffect>());
        }
    }
}
