using UnityEngine;

namespace ChickenShooter
{
    public enum WaveType { Chickens, Asteroids }

    public enum FormationShape { Grid, V, Compact }

    // One round pattern. Levels reuse these with their own difficulty multipliers.
    [CreateAssetMenu(menuName = "Chicken Shooter/Wave", fileName = "Wave")]
    public class WaveDataSO : ScriptableObject
    {
        public WaveType type;

        [Header("Chickens")]
        public Chicken chickenPrefab;
        public int count = 24;
        public float health = 2f;
        public float moveSpeed = 6f;
        [Tooltip("Random seconds between two eggs of one chicken.")]
        public Vector2 eggInterval = new Vector2(5f, 12f);
        public float eggSpeed = 3.5f;
        [Tooltip("Seconds between two dive attacks of the formation.")]
        public float diveInterval = 4f;
        public float diveSpeed = 7f;
        [Range(0f, 1f)] public float giftChance = 0.08f;
        [Range(0f, 1f)] public float foodChance = 0.4f;

        [Header("Formation")]
        public FormationShape shape;
        public int columns = 8;
        public Vector2 spacing = new Vector2(1.4f, 1.1f);
        public float swayAmplitude = 1f;
        public float swaySpeed = 0.8f;
        [Tooltip("Moves the whole formation up (positive) or down.")]
        public float verticalOffset;

        [Header("Entry")]
        [Tooltip("Waypoints of the curve from above the screen to the formation, given for the left side.")]
        public Vector2[] entryPath;
        [Tooltip("Every second chicken uses the mirrored path.")]
        public bool mirrorEveryOther = true;
        public float spawnDelay = 0.12f;

        [Header("Asteroids")]
        public Asteroid asteroidPrefab;
        public int asteroidCount = 30;
        public float asteroidInterval = 0.6f;
        public float asteroidHealth = 3f;
        public Vector2 asteroidSpeed = new Vector2(2f, 4f);
    }
}
