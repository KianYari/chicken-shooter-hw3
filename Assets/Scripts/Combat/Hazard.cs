using System.Collections.Generic;
using UnityEngine;

namespace ChickenShooter
{
    // Anything that hurts the ship and can be shot: chickens, eggs and asteroids.
    public abstract class Hazard : MonoBehaviour
    {
        static readonly List<Hazard> active = new List<Hazard>();

        [SerializeField] int scoreValue;
        [SerializeField] PooledEffect deathEffect;

        float health;

        public static IReadOnlyList<Hazard> Active => active;
        public bool IsAlive { get; private set; }

        protected virtual void OnEnable()
        {
            IsAlive = true;
            active.Add(this);
        }

        protected virtual void OnDisable()
        {
            IsAlive = false;
            active.Remove(this);
        }

        protected void SetHealth(float value) => health = value;

        public void TakeDamage(float amount)
        {
            if (!IsAlive) return;

            health -= amount;
            if (health <= 0f) Kill(true);
        }

        public void HitByBomb()
        {
            if (IsAlive) Kill(true);
        }

        public void RamPlayer()
        {
            if (IsAlive) Kill(false);
        }

        // Leaves the screen without any effect or reward.
        protected void Despawn()
        {
            IsAlive = false;
            GetComponent<PooledObject>().Release();
        }

        void Kill(bool byPlayer)
        {
            if (deathEffect != null) PoolManager.Instance.Spawn(deathEffect, transform.position, Quaternion.identity);

            if (byPlayer)
            {
                GameManager.Instance.Stats.AddScore(scoreValue);
                OnShotDown();
            }

            Despawn();
        }

        protected virtual void OnShotDown() { }
    }
}
