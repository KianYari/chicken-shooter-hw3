using System;
using UnityEngine;

namespace ChickenShooter
{
    // A round of a level: a wave pattern plus how hard this level makes it.
    [Serializable]
    public class RoundEntry
    {
        public WaveDataSO wave;
        public float healthMultiplier = 1f;
        public float speedMultiplier = 1f;
        [Tooltip("Higher values mean eggs and dives come more often.")]
        public float fireRateMultiplier = 1f;
    }

    [CreateAssetMenu(menuName = "Chicken Shooter/Level", fileName = "Level")]
    public class LevelDataSO : ScriptableObject
    {
        public int levelNumber = 1;
        public string sceneName;
        public string title;
        public AudioClip music;

        [Header("Theme")]
        public Color backgroundColor = Color.black;
        public Color starColor = Color.white;
        public Sprite backdrop;

        public RoundEntry[] rounds;
    }
}
