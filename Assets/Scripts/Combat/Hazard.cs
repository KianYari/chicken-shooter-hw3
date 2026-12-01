using System.Collections.Generic;
using UnityEngine;

namespace ChickenShooter
{
    // Anything that hurts the ship and can be shot: chickens, eggs, feathers, asteroids and bosses.
    public abstract class Hazard : MonoBehaviour
    {
        static readonly List<Hazard> active = new List<Hazard>();

        [SerializeField] int scoreValue;
        [SerializeField] PooledEffect deathEffect;

        public static IReadOnlyList<Hazard> Active => active;
        public bool IsAlive { get; private set; }
        public float Health { get; private set; }

        protected virtual bool Invulnerable => false;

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

        protected void SetHealth(float value) => Health = value;

        public void TakeDamage(float amount)
        {
            if (!IsAlive || Invulnerable) return;

            Health -= amount;
            if (Health <= 0f)
            {
                Kill(true);
                return;
            }

            if (TryGetComponent(out DamageFlash flash)) flash.Flash();
            OnDamaged();
        }

        public virtual void HitByBomb()
        {
            if (IsAlive) Kill(true);
        }

        public virtual void RamPlayer()
        {
            if (IsAlive) Kill(false);
        }

        // Disappears without any reward, for example when the boss it came with is gone.
        public void Remove()
        {
            if (IsAlive) Despawn();
        }

        // Leaves the screen without any effect or reward.
        protected void Despawn()
        {
            IsAlive = false;
            GetComponent<PooledObject>().Release();
        }

        protected void SpawnDeathEffect()
        {
            if (deathEffect != null) PoolManager.Instance.Spawn(deathEffect, transform.position, Quaternion.identity);
        }

        void Kill(bool byPlayer)
        {
            SpawnDeathEffect();
            Despawn();

            if (!byPlayer) return;

            GameManager.Instance.Stats.AddScore(scoreValue);
            OnShotDown();
        }

        protected virtual void OnDamaged() { }

        protected virtual void OnShotDown() { }
    }
}
