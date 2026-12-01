using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ChickenShooter
{
    // The big enemy at the end of a level. What it does at any moment is decided by its current BossState.
    [RequireComponent(typeof(SpriteRenderer))]
    public class Boss : Hazard
    {
        [SerializeField] EnemyProjectile eggPrefab;
        [SerializeField] EnemyProjectile featherPrefab;
        [SerializeField] Shockwave shockwavePrefab;
        [SerializeField] AudioClip attackSound;
        [SerializeField] AudioClip enrageSound;
        [SerializeField] Color enragedColor = new Color(1f, 0.45f, 0.4f);

        int attackIndex;
        float maxHealth;

        public BossDataSO Data { get; private set; }
        public BossState State { get; private set; }
        public FormationController Formation { get; private set; }
        public Transform Player { get; private set; }
        public bool Enraged { get; private set; }
        public float MaxHealth => maxHealth;
        public float HealthFraction => Mathf.Clamp01(Health / maxHealth);

        public event Action<float> HealthChanged;

        // Nothing can hurt the boss while it is still flying in.
        protected override bool Invulnerable => State is EnterState;

        // Where the boss waits between its attacks.
        public Vector2 Home => new Vector2(0f, ScreenBounds.World.yMax - 3.3f);

        public void Begin(BossDataSO data, FormationController formation, Transform player)
        {
            Data = data;
            Formation = formation;
            Player = player;
            maxHealth = data.health;
            attackIndex = 0;
            Enraged = false;
            State = null;
            SetHealth(maxHealth);
            GetComponent<SpriteRenderer>().color = Color.white;
            transform.position = new Vector3(0f, ScreenBounds.World.yMax + 3f, 0f);
            ChangeState(new EnterState(this));
        }

        public void ChangeState(BossState next)
        {
            State?.Exit();
            State = next;
            State.Enter();
        }

        public void NextAttack() => ChangeState(CreateAttack(Data.attacks[attackIndex++ % Data.attacks.Length]));

        public void MoveTowards(Vector2 target, float speed) =>
            transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // Side to side around home.
        public Vector2 PatrolPoint(float time, float speed)
        {
            float width = Mathf.Max(0f, Mathf.Min(6f, ScreenBounds.World.width / 2f - 2f));
            return Home + new Vector2(Mathf.Sin(time * speed) * width, Mathf.Sin(time * speed * 2.3f) * 0.4f);
        }

        public void ThrowEggs(int count, float spread) =>
            Fan(eggPrefab, count, Vector2.down, spread, Data.eggSpeed, 0.2f);

        public void ThrowFeathers(int count, float spread, Vector2 aim) =>
            Fan(featherPrefab, count, aim, spread, Data.featherSpeed, 0f);

        // A full circle of feathers.
        public void FeatherRing(int count, float turn)
        {
            for (int i = 0; i < count; i++)
                Shoot(featherPrefab, Quaternion.Euler(0f, 0f, turn + 360f * i / count) * Vector2.down, Data.featherSpeed * 0.8f);

            GameManager.Instance.Audio.Play(attackSound);
        }

        public override void HitByBomb() => TakeDamage(maxHealth * Data.bombDamage);

        // The boss survives a collision with the ship.
        public override void RamPlayer() { }

        void Update() => State?.Tick(Time.deltaTime);

        protected override void OnDamaged()
        {
            HealthChanged?.Invoke(HealthFraction);

            if (Enraged || HealthFraction > Data.enrageThreshold) return;

            Enraged = true;
            GetComponent<SpriteRenderer>().color = enragedColor;
            GameManager.Instance.Audio.Play(enrageSound);
            CameraShake.Instance.Shake(0.25f);
            ChangeState(new EnragedState(this));
        }

        protected override void OnShotDown()
        {
            HealthChanged?.Invoke(0f);
            PoolManager.Instance.Spawn(shockwavePrefab, transform.position, Quaternion.identity);
        }

        BossState CreateAttack(BossAttack attack)
        {
            switch (attack)
            {
                case BossAttack.Charge: return new ChargeState(this);
                case BossAttack.FeatherNova: return new FeatherNovaState(this);
                default: return new EggStormState(this);
            }
        }

        // Projectiles spread evenly over an angle around the aim direction.
        void Fan(EnemyProjectile prefab, int count, Vector2 aim, float spread, float speed, float speedJitter)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = count > 1 ? Mathf.Lerp(-spread / 2f, spread / 2f, i / (count - 1f)) : 0f;
                float jitter = 1f + Random.Range(-speedJitter, speedJitter);
                Shoot(prefab, Quaternion.Euler(0f, 0f, angle) * aim.normalized, speed * jitter);
            }

            GameManager.Instance.Audio.Play(attackSound);
        }

        void Shoot(EnemyProjectile prefab, Vector2 direction, float speed)
        {
            Vector3 from = transform.position + (Vector3)(direction * 0.8f);
            PoolManager.Instance.Spawn(prefab, from, Quaternion.identity).Launch(direction * speed);
        }
    }
}
