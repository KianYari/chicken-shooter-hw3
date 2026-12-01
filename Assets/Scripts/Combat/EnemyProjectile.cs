using UnityEngine;

namespace ChickenShooter
{
    // An egg or a boss feather flying in a straight line. Both can be shot down.
    public class EnemyProjectile : Hazard
    {
        [Tooltip("Turns the sprite into the flight direction, as for feathers.")]
        [SerializeField] bool faceVelocity;
        [Tooltip("Breaks with its effect when it reaches the bottom of the screen, as eggs do.")]
        [SerializeField] bool breaksAtBottom;

        Vector2 velocity;

        public void Launch(Vector2 newVelocity)
        {
            velocity = newVelocity;
            SetHealth(1f);
            transform.rotation = faceVelocity
                ? Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, velocity))
                : Quaternion.identity;
        }

        void Update()
        {
            transform.position += (Vector3)(velocity * Time.deltaTime);

            if (breaksAtBottom && transform.position.y < ScreenBounds.World.yMin + 0.2f)
            {
                SpawnDeathEffect();
                Despawn();
                return;
            }

            if (ScreenBounds.IsOutside(transform.position, 0.8f)) Despawn();
        }
    }
}
