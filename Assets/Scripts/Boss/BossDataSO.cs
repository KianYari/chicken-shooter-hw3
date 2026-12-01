using UnityEngine;

namespace ChickenShooter
{
    public enum BossAttack { EggStorm, Charge, FeatherNova }

    [CreateAssetMenu(menuName = "Chicken Shooter/Boss", fileName = "Boss")]
    public class BossDataSO : ScriptableObject
    {
        public string bossName;
        public Boss prefab;
        public float health = 150f;
        public float moveSpeed = 3f;
        [Tooltip("Attacks used in this order, over and over, until the boss is enraged.")]
        public BossAttack[] attacks = { BossAttack.EggStorm, BossAttack.Charge };
        [Tooltip("Seconds one egg storm or feather nova lasts.")]
        public float attackTime = 5f;

        [Header("Egg storm")]
        public float eggInterval = 0.9f;
        public int eggsPerVolley = 5;
        public float eggSpeed = 4f;

        [Header("Charge")]
        public float chargeWarning = 0.8f;
        public float chargeSpeed = 10f;
        public int feathersPerBurst = 8;
        public float featherSpeed = 5f;

        [Header("Feather nova")]
        public float novaInterval = 1.2f;
        public int novaFeathers = 14;

        [Header("Enraged")]
        [Range(0f, 1f)] public float enrageThreshold = 0.3f;
        public float enragedInterval = 0.55f;
        [Tooltip("Small chickens called in while enraged.")]
        public WaveDataSO minionWave;
        public float summonDelay = 3f;

        [Header("Missile")]
        [Tooltip("Part of the full health one missile takes away.")]
        [Range(0.15f, 0.2f)] public float bombDamage = 0.18f;
    }
}
