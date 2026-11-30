using UnityEngine;

namespace ChickenShooter
{
    public class Egg : Hazard
    {
        float speed;

        public void Drop(float fallSpeed)
        {
            speed = fallSpeed;
            SetHealth(1f);
        }

        void Update()
        {
            transform.position += Vector3.down * (speed * Time.deltaTime);
            if (transform.position.y < ScreenBounds.World.yMin - 0.5f) Despawn();
        }
    }
}
