using UnityEngine;

namespace ChickenShooter
{
    // A ring that grows and fades after a big explosion.
    [RequireComponent(typeof(SpriteRenderer))]
    public class Shockwave : MonoBehaviour
    {
        [SerializeField] float duration = 0.6f;
        [SerializeField] Vector2 scale = new Vector2(0.3f, 9f);

        float age;

        void OnEnable()
        {
            age = 0f;
            Apply(0f);
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= duration)
            {
                GetComponent<PooledObject>().Release();
                return;
            }

            Apply(age / duration);
        }

        void Apply(float t)
        {
            transform.localScale = Vector3.one * Mathf.Lerp(scale.x, scale.y, 1f - (1f - t) * (1f - t));
            var body = GetComponent<SpriteRenderer>();
            Color color = body.color;
            color.a = 1f - t;
            body.color = color;
        }
    }
}
