using UnityEngine;

namespace ChickenShooter
{
    // Stars and one large backdrop that drift downwards, colored by the level theme.
    public class ScrollingBackground : MonoBehaviour
    {
        [SerializeField] LevelDataSO level;
        [SerializeField] Sprite starSprite;
        [SerializeField] int starCount = 90;
        [SerializeField] Vector2 starSpeed = new Vector2(0.4f, 2.2f);

        Transform[] stars;
        float[] speeds;

        void Start()
        {
            Camera.main.backgroundColor = level.backgroundColor;
            if (level.backdrop != null) CreateBackdrop();
            CreateStars();
        }

        void CreateBackdrop()
        {
            SpriteRenderer backdrop = new GameObject("Backdrop").AddComponent<SpriteRenderer>();
            backdrop.transform.SetParent(transform);
            backdrop.transform.position = new Vector3(4.5f, -1.5f, 0f);
            backdrop.sprite = level.backdrop;
            backdrop.sortingOrder = -20;
            backdrop.color = new Color(1f, 1f, 1f, 0.55f);
        }

        void CreateStars()
        {
            stars = new Transform[starCount];
            speeds = new float[starCount];
            Rect screen = ScreenBounds.World;

            for (int i = 0; i < starCount; i++)
            {
                SpriteRenderer star = new GameObject("Star").AddComponent<SpriteRenderer>();
                float depth = Random.value;
                star.sprite = starSprite;
                star.sortingOrder = -10;
                star.color = level.starColor * new Color(1f, 1f, 1f, 0.25f + depth * 0.75f);
                star.transform.SetParent(transform);
                star.transform.localScale = Vector3.one * (0.3f + depth * 0.7f);
                star.transform.position = new Vector3(Random.Range(screen.xMin, screen.xMax), Random.Range(screen.yMin, screen.yMax), 0f);
                stars[i] = star.transform;
                speeds[i] = Mathf.Lerp(starSpeed.x, starSpeed.y, depth);
            }
        }

        void Update()
        {
            Rect screen = ScreenBounds.World;

            for (int i = 0; i < stars.Length; i++)
            {
                Vector3 position = stars[i].position + Vector3.down * (speeds[i] * Time.deltaTime);
                if (position.y < screen.yMin) position = new Vector3(Random.Range(screen.xMin, screen.xMax), screen.yMax, 0f);
                stars[i].position = position;
            }
        }
    }
}
