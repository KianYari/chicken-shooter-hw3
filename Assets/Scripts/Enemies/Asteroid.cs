using UnityEngine;

namespace ChickenShooter
{
    public class Asteroid : Hazard
    {
        Vector2 velocity;
        float spin;

        public void Launch(Vector2 newVelocity, float health)
        {
            velocity = newVelocity;
            spin = Random.Range(-90f, 90f);
            SetHealth(health);
            transform.localScale = Vector3.one * Random.Range(0.8f, 1.25f);
        }

        void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);
            transform.Rotate(0f, 0f, spin * Time.deltaTime);

            Rect screen = ScreenBounds.World;
            if (transform.position.y < screen.yMin - 1.5f) Despawn();
        }
    }
}
