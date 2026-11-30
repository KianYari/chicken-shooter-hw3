using System;
using UnityEngine;

namespace ChickenShooter
{
    // Player progress that survives scene changes. Everything that cares about it listens to the events.
    public class PlayerStats
    {
        public const int StartLives = 3;
        public const int StartMissiles = 2;
        public const int MinPower = 1;
        public const int MaxPower = 3;

        public int Lives { get; private set; } = StartLives;
        public int Missiles { get; private set; } = StartMissiles;
        public int PowerLevel { get; private set; } = MinPower;
        public int Score { get; private set; }

        public event Action<int> LivesChanged;
        public event Action<int> MissilesChanged;
        public event Action<int> PowerChanged;
        public event Action<int> ScoreChanged;
        public event Action Died;

        public void Reset(int score = 0)
        {
            Lives = StartLives;
            Missiles = StartMissiles;
            PowerLevel = MinPower;
            Score = score;
            LivesChanged?.Invoke(Lives);
            MissilesChanged?.Invoke(Missiles);
            PowerChanged?.Invoke(PowerLevel);
            ScoreChanged?.Invoke(Score);
        }

        public void AddScore(int amount)
        {
            Score += amount;
            ScoreChanged?.Invoke(Score);
        }

        // One hit costs a life and one weapon level.
        public void TakeHit()
        {
            if (Lives <= 0) return;

            Lives--;
            LivesChanged?.Invoke(Lives);
            SetPower(PowerLevel - 1);
            if (Lives == 0) Died?.Invoke();
        }

        public void UpgradePower() => SetPower(PowerLevel + 1);

        public bool TryUseMissile()
        {
            if (Missiles <= 0) return false;

            Missiles--;
            MissilesChanged?.Invoke(Missiles);
            return true;
        }

        void SetPower(int value)
        {
            value = Mathf.Clamp(value, MinPower, MaxPower);
            if (value == PowerLevel) return;

            PowerLevel = value;
            PowerChanged?.Invoke(PowerLevel);
        }
    }
}
