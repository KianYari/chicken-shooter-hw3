using UnityEngine;

namespace ChickenShooter
{
    public class Chicken : Hazard
    {
        public enum State { Entering, InFormation, Diving, Returning }

        [SerializeField] EnemyProjectile eggPrefab;
        [SerializeField] GiftBox giftPrefab;
        [SerializeField] FoodPickup[] foodPrefabs;
        [SerializeField] AudioClip layEggSound;
        [Tooltip("Largest angle away from straight down during a dive.")]
        [SerializeField] float maxDiveAngle = 40f;

        FormationController formation;
        Vector2[] path;
        int slot;
        float pathPosition;
        float moveSpeed;
        float diveSpeed;
        float eggSpeed;
        float giftChance;
        float foodChance;
        float eggTimer;
        Vector2 eggInterval;
        Vector2 diveDirection;

        public State CurrentState { get; private set; }

        public void Spawn(WaveDataSO wave, RoundEntry round, FormationController owner, int slotIndex, Vector2[] entryPath)
        {
            formation = owner;
            slot = slotIndex;
            // The last point of the path is the formation slot, which keeps moving.
            path = new Vector2[entryPath.Length + 1];
            entryPath.CopyTo(path, 0);
            path[path.Length - 1] = formation.SlotPosition(slot);
            pathPosition = 0f;

            SetHealth(wave.health * round.healthMultiplier);
            moveSpeed = wave.moveSpeed * round.speedMultiplier;
            diveSpeed = wave.diveSpeed * round.speedMultiplier;
            eggSpeed = wave.eggSpeed * round.speedMultiplier;
            eggInterval = wave.eggInterval / round.fireRateMultiplier;
            giftChance = wave.giftChance;
            foodChance = wave.foodChance;
            // The first egg may come early, so the flock attacks soon after it has settled.
            eggTimer = Random.Range(0.5f, eggInterval.y);

            transform.position = path[0];
            CurrentState = State.Entering;
        }

        public void StartDive(Vector2 target)
        {
            if (CurrentState != State.InFormation) return;

            Vector2 aim = target - (Vector2)transform.position;
            float angle = Mathf.Clamp(Vector2.SignedAngle(Vector2.down, aim), -maxDiveAngle, maxDiveAngle);
            diveDirection = Quaternion.Euler(0f, 0f, angle) * Vector2.down;
            CurrentState = State.Diving;
        }

        void Update()
        {
            switch (CurrentState)
            {
                case State.Entering: UpdateEntering(); break;
                case State.InFormation: UpdateInFormation(); break;
                case State.Diving: UpdateDiving(); break;
                case State.Returning: UpdateReturning(); break;
            }
        }

        void UpdateEntering()
        {
            path[path.Length - 1] = formation.SlotPosition(slot);

            int segment = Mathf.Min((int)pathPosition, path.Length - 2);
            float length = Mathf.Max(0.5f, Vector2.Distance(path[segment], path[segment + 1]));
            pathPosition += moveSpeed * Time.deltaTime / length;

            if (pathPosition >= path.Length - 1)
            {
                CurrentState = State.InFormation;
                transform.position = path[path.Length - 1];
                return;
            }

            transform.position = Spline.Evaluate(path, pathPosition);
        }

        void UpdateInFormation()
        {
            transform.position = formation.SlotPosition(slot);

            eggTimer -= Time.deltaTime;
            if (eggTimer > 0f) return;

            eggTimer = Random.Range(eggInterval.x, eggInterval.y);
            PoolManager.Instance.Spawn(eggPrefab, transform.position + Vector3.down * 0.5f, Quaternion.identity)
                .Launch(Vector2.down * eggSpeed);
            GameManager.Instance.Audio.Play(layEggSound);
        }

        // No eggs while diving: only the body can hurt the ship.
        void UpdateDiving()
        {
            transform.position += (Vector3)(diveDirection * (diveSpeed * Time.deltaTime));

            if (!ScreenBounds.IsOutside(transform.position, 1f)) return;

            transform.position = new Vector3(formation.SlotPosition(slot).x, ScreenBounds.World.yMax + 1f, 0f);
            CurrentState = State.Returning;
        }

        void UpdateReturning()
        {
            Vector2 target = formation.SlotPosition(slot);
            transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            if (((Vector2)transform.position - target).sqrMagnitude < 0.01f) CurrentState = State.InFormation;
        }

        protected override void OnShotDown()
        {
            if (Random.value < giftChance) PoolManager.Instance.Spawn(giftPrefab, transform.position, Quaternion.identity);

            if (Random.value < foodChance)
            {
                FoodPickup food = foodPrefabs[Random.Range(0, foodPrefabs.Length)];
                PoolManager.Instance.Spawn(food, transform.position + Vector3.down * 0.3f, Quaternion.identity);
            }
        }
    }
}
