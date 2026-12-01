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
        public const int FoodGoal = 10;

        public int Lives { get; private set; } = StartLives;
        public int Missiles { get; private set; } = StartMissiles;
        public int PowerLevel { get; private set; } = MinPower;
        public int Score { get; private set; }
        public int Food { get; private set; }

        public event Action<int> LivesChanged;
        public event Action<int> MissilesChanged;
        public event Action<int> PowerChanged;
        public event Action<int> ScoreChanged;
        public event Action<int> FoodChanged;
        public event Action Died;

        // A fresh ship, as in a new game or a retry.
        public void Reset(int score = 0) => Set(StartLives, StartMissiles, MinPower, score, 0);

        public void Load(SaveData data) => Set(data.lives, data.missiles, data.powerLevel, data.score, data.food);

        public void AddScore(int amount)
        {
            Score += amount;
            ScoreChanged?.Invoke(Score);
        }

        // A full food bar is traded for one missile.
        public void AddFood(int amount)
        {
            Food += amount;
            if (Food >= FoodGoal)
            {
                Food = 0;
                Missiles++;
                MissilesChanged?.Invoke(Missiles);
            }

            FoodChanged?.Invoke(Food);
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

        void Set(int lives, int missiles, int power, int score, int food)
        {
            Lives = Mathf.Clamp(lives, 1, StartLives);
            Missiles = Mathf.Max(0, missiles);
            PowerLevel = Mathf.Clamp(power, MinPower, MaxPower);
            Score = Mathf.Max(0, score);
            Food = Mathf.Clamp(food, 0, FoodGoal - 1);
            LivesChanged?.Invoke(Lives);
            MissilesChanged?.Invoke(Missiles);
            PowerChanged?.Invoke(PowerLevel);
            ScoreChanged?.Invoke(Score);
            FoodChanged?.Invoke(Food);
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
