using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChickenShooter
{
    // Lives for the whole game (DontDestroyOnLoad): owns the player stats and decides which scene comes next.
    // Every scene holds one copy of the prefab, so any scene can be played directly. Extra copies remove themselves.
    [DefaultExecutionOrder(-200)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] LevelDataSO[] levels;
        [SerializeField] string menuSceneName = "MainMenu";

        int levelStartScore;

        public PlayerStats Stats { get; } = new PlayerStats();
        public LevelDataSO[] Levels => levels;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartNewGame()
        {
            Stats.Reset();
            LoadLevel(levels[0]);
        }

        public bool IsLastLevel(LevelDataSO level) => Array.IndexOf(levels, level) == levels.Length - 1;

        // Moves on with the same lives, score, missiles and weapon level.
        public void CompleteLevel(LevelDataSO level)
        {
            if (IsLastLevel(level)) LoadMenu();
            else LoadLevel(levels[Array.IndexOf(levels, level) + 1]);
        }

        // Starts the level again from round 1 with a fresh ship.
        public void RetryLevel(LevelDataSO level)
        {
            Stats.Reset(levelStartScore);
            LoadLevel(level);
        }

        public void LoadMenu() => SceneManager.LoadScene(menuSceneName);

        void LoadLevel(LevelDataSO level)
        {
            levelStartScore = Stats.Score;
            SceneManager.LoadScene(level.sceneName);
        }
    }
}
