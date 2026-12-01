using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChickenShooter
{
    // Lives for the whole game (DontDestroyOnLoad): owns the player stats, decides which scene comes next
    // and when the game is saved.
    // Every scene holds one copy of the prefab, so any scene can be played directly. Extra copies remove themselves.
    [DefaultExecutionOrder(-200)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] LevelDataSO[] levels;
        [SerializeField] string menuSceneName = "MainMenu";
        [SerializeField] AudioManager audioManager;

        LevelDataSO currentLevel;
        // The level to resume from while the message of a cleared level is still on screen.
        LevelDataSO clearedInto;
        int levelStartScore;
        int startRound = 1;

        public PlayerStats Stats { get; } = new PlayerStats();
        public AudioManager Audio => audioManager;
        public bool CanContinue => TryReadSave(out _, out _);

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Stats.Died += SaveForRetry;
        }

        public void StartNewGame()
        {
            clearedInto = null;
            SaveSystem.Delete();
            Stats.Reset();
            LoadLevel(levels[0]);
        }

        // The saved values go into the stats first, then the scene loads and starts the saved round.
        public void ContinueGame()
        {
            if (!TryReadSave(out SaveData data, out LevelDataSO level)) return;

            Stats.Load(data);
            levelStartScore = data.levelStartScore;
            startRound = Mathf.Clamp(data.roundIndex, 1, level.rounds.Length);
            SceneManager.LoadScene(level.sceneName);
        }

        // The round a freshly loaded level has to start with. Used only once.
        public int TakeStartRound()
        {
            int round = startRound;
            startRound = 1;
            return round;
        }

        // Auto save: called whenever a round starts.
        public void BeginRound(LevelDataSO level, int round)
        {
            currentLevel = level;
            clearedInto = null;
            SaveSystem.Write(Snapshot(level, round));
        }

        public bool IsLastLevel(LevelDataSO level) => Array.IndexOf(levels, level) == levels.Length - 1;

        // Saved as soon as the boss falls, so quitting during the message does not replay it.
        public void ClearLevel(LevelDataSO level)
        {
            if (IsLastLevel(level))
            {
                SaveSystem.Delete();
                return;
            }

            clearedInto = NextLevel(level);
            SaveCheckpoint();
        }

        // Also called when something is caught after the boss has fallen, so it is not lost on exit.
        public void SaveCheckpoint()
        {
            if (clearedInto == null) return;

            levelStartScore = Stats.Score;
            SaveSystem.Write(Snapshot(clearedInto, 1));
        }

        // Moves on with the same lives, score, missiles, weapon level and food.
        public void LoadNextLevel(LevelDataSO level) => LoadLevel(NextLevel(level));

        // Starts the level again from round 1 with a fresh ship.
        public void RetryLevel(LevelDataSO level)
        {
            Stats.Reset(levelStartScore);
            LoadLevel(level);
        }

        public void LoadMenu()
        {
            clearedInto = null;
            SceneManager.LoadScene(menuSceneName);
        }

        // The moment the last life is lost, the save goes back to round 1 of this level.
        void SaveForRetry()
        {
            if (currentLevel == null) return;

            SaveSystem.Write(new SaveData
            {
                levelIndex = currentLevel.levelNumber,
                roundIndex = 1,
                score = levelStartScore,
                levelStartScore = levelStartScore,
            });
        }

        SaveData Snapshot(LevelDataSO level, int round) => new SaveData
        {
            levelIndex = level.levelNumber,
            roundIndex = round,
            score = Stats.Score,
            levelStartScore = levelStartScore,
            lives = Stats.Lives,
            missiles = Stats.Missiles,
            powerLevel = Stats.PowerLevel,
            food = Stats.Food,
        };

        bool TryReadSave(out SaveData data, out LevelDataSO level)
        {
            level = null;
            if (!SaveSystem.TryRead(out data)) return false;

            int number = data.levelIndex;
            level = Array.Find(levels, l => l.levelNumber == number);
            return level != null;
        }

        LevelDataSO NextLevel(LevelDataSO level) => levels[Array.IndexOf(levels, level) + 1];

        void LoadLevel(LevelDataSO level)
        {
            levelStartScore = Stats.Score;
            startRound = 1;
            SceneManager.LoadScene(level.sceneName);
        }
    }
}
