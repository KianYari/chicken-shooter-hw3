using System;
using UnityEngine;

namespace ChickenShooter
{
    // Exactly what is written to savegame.json.
    [Serializable]
    public class SaveData
    {
        public int levelIndex = 1;
        public int roundIndex = 1;
        public int score;
        [Tooltip("Score the player had when this level began. A retry goes back to it.")]
        public int levelStartScore;
        public int lives = PlayerStats.StartLives;
        public int missiles = PlayerStats.StartMissiles;
        public int powerLevel = PlayerStats.MinPower;
        public int food;
    }
}
