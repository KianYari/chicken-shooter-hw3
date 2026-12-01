using UnityEngine;

namespace ChickenShooter
{
    public class Bullet : MonoBehaviour
    {
        float speed;
        float damage;

        public void Launch(WeaponDataSO weapon)
        {
            speed = weapon.bulletSpeed;
            damage = weapon.damage;
            GetComponent<SpriteRenderer>().sprite = weapon.sprite;
        }

        void Update()
        {
            transform.position += transform.up * (speed * Time.deltaTime);
            if (ScreenBounds.IsOutside(transform.position, 0.5f)) GetComponent<PooledObject>().Release();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            PooledObject pooled = GetComponent<PooledObject>();
            if (!pooled.InUse || !other.TryGetComponent(out Hazard hazard) || !hazard.IsAlive) return;

            // Chickens that are still above the screen cannot be hit.
            if (ScreenBounds.IsOutside(hazard.transform.position, 0f)) return;

            pooled.Release();
            hazard.TakeDamage(damage);
        }
    }
}
