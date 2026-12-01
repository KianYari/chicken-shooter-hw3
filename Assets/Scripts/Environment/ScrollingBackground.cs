using System.Collections.Generic;
using UnityEngine;

namespace ChickenShooter
{
    // Parallax background: three star layers, drifting shapes and a large backdrop, all themed by the level.
    // Nearer things are bigger, brighter and faster.
    public class ScrollingBackground : MonoBehaviour
    {
        [System.Serializable]
        struct StarLayer
        {
            public int count;
            public float speed;
            public float scale;
            public float alpha;
        }

        class Drifter
        {
            public Transform transform;
            public float speed;
            public float margin;
            public float spin;
        }

        [SerializeField] LevelDataSO level;
        [SerializeField] Sprite starSprite;
        [SerializeField] StarLayer[] starLayers =
        {
            new StarLayer { count = 70, speed = 0.35f, scale = 0.35f, alpha = 0.35f },
            new StarLayer { count = 35, speed = 1f, scale = 0.65f, alpha = 0.65f },
            new StarLayer { count = 14, speed = 2.4f, scale = 1f, alpha = 1f },
        };

        readonly List<Drifter> drifters = new List<Drifter>();

        void Start()
        {
            Camera.main.backgroundColor = level.backgroundColor;
            Rect screen = ScreenBounds.World;

            if (level.backdrop != null)
            {
                Add("Backdrop", level.backdrop, new Vector2(4.5f, -1f), 1f, new Color(1f, 1f, 1f, 0.55f), -30, 0.04f, 5f, 0f);
            }

            if (level.driftSprite != null)
            {
                for (int i = 0; i < level.driftCount; i++)
                {
                    float depth = Random.value;
                    Add("Drift", level.driftSprite, RandomPoint(screen), 0.4f + depth, level.driftColor, -20,
                        0.3f + depth * 0.8f, 2f, Random.Range(-25f, 25f));
                }
            }

            for (int layer = 0; layer < starLayers.Length; layer++)
            {
                StarLayer stars = starLayers[layer];
                for (int i = 0; i < stars.count; i++)
                {
                    Color color = level.starColor * new Color(1f, 1f, 1f, stars.alpha);
                    Add("Star", starSprite, RandomPoint(screen), stars.scale, color, -15 + layer, stars.speed, 0.2f, 0f);
                }
            }
        }

        void Add(string name, Sprite sprite, Vector2 position, float scale, Color color, int order, float speed,
            float margin, float spin)
        {
            SpriteRenderer shape = new GameObject(name).AddComponent<SpriteRenderer>();
            shape.sprite = sprite;
            shape.color = color;
            shape.sortingOrder = order;
            shape.transform.SetParent(transform);
            shape.transform.position = position;
            shape.transform.localScale = Vector3.one * scale;
            drifters.Add(new Drifter { transform = shape.transform, speed = speed, margin = margin, spin = spin });
        }

        static Vector2 RandomPoint(Rect area) =>
            new Vector2(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax));

        void Update()
        {
            Rect screen = ScreenBounds.World;

            foreach (Drifter item in drifters)
            {
                Vector3 position = item.transform.position + Vector3.down * (item.speed * Time.deltaTime);

                // Whatever leaves at the bottom comes back from the top.
                if (position.y < screen.yMin - item.margin)
                    position = new Vector3(Random.Range(screen.xMin, screen.xMax), screen.yMax + item.margin, 0f);

                item.transform.position = position;
                item.transform.Rotate(0f, 0f, item.spin * Time.deltaTime);
            }
        }
    }
}
