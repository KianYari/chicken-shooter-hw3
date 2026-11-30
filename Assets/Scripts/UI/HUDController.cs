using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenShooter
{
    // Shows the game state. It only listens to events and never changes the gameplay itself,
    // apart from the two buttons of the game over panel.
    public class HUDController : MonoBehaviour
    {
        [SerializeField] RoundManager rounds;
        [SerializeField] Text roundText;
        [SerializeField] Text scoreText;
        [SerializeField] Text missileText;
        [SerializeField] Text powerText;
        [SerializeField] Image[] lifeIcons;
        [SerializeField] Text bannerText;
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] Button retryButton;
        [SerializeField] Button menuButton;
        [SerializeField] float bannerTime = 1.8f;

        PlayerStats stats;

        void OnEnable()
        {
            stats = GameManager.Instance.Stats;
            stats.LivesChanged += ShowLives;
            stats.ScoreChanged += ShowScore;
            stats.MissilesChanged += ShowMissiles;
            stats.PowerChanged += ShowPower;
            stats.Died += ShowGameOver;
            rounds.RoundStarted += ShowRound;
            rounds.LevelCompleted += ShowLevelCompleted;
            retryButton.onClick.AddListener(Retry);
            menuButton.onClick.AddListener(GoToMenu);

            // The stats came from the previous scene, so draw them once.
            ShowLives(stats.Lives);
            ShowScore(stats.Score);
            ShowMissiles(stats.Missiles);
            ShowPower(stats.PowerLevel);
            gameOverPanel.SetActive(false);
        }

        void OnDisable()
        {
            stats.LivesChanged -= ShowLives;
            stats.ScoreChanged -= ShowScore;
            stats.MissilesChanged -= ShowMissiles;
            stats.PowerChanged -= ShowPower;
            stats.Died -= ShowGameOver;
            rounds.RoundStarted -= ShowRound;
            rounds.LevelCompleted -= ShowLevelCompleted;
            retryButton.onClick.RemoveListener(Retry);
            menuButton.onClick.RemoveListener(GoToMenu);
        }

        void ShowLives(int lives)
        {
            for (int i = 0; i < lifeIcons.Length; i++) lifeIcons[i].enabled = i < lives;
        }

        void ShowScore(int score) => scoreText.text = $"SCORE  {score}";

        void ShowMissiles(int missiles) => missileText.text = $"MISSILES  {missiles}";

        void ShowPower(int power) => powerText.text = $"POWER  {power} / {PlayerStats.MaxPower}";

        void ShowRound(int round, int total)
        {
            roundText.text = $"Level {rounds.Level.levelNumber} - Round {round}";
            string title = round == 1 ? $"{rounds.Level.title}\n" : "";
            ShowBanner($"{title}Round {round} / {total}", bannerTime);
        }

        void ShowLevelCompleted(LevelDataSO level)
        {
            string message = GameManager.Instance.IsLastLevel(level)
                ? "All levels complete!\nThe galaxy is safe."
                : $"Level {level.levelNumber} complete!";
            ShowBanner(message, 0f);
        }

        // A time of zero keeps the banner on screen.
        void ShowBanner(string message, float time)
        {
            CancelInvoke(nameof(HideBanner));
            bannerText.text = message;
            bannerText.enabled = true;
            if (time > 0f) Invoke(nameof(HideBanner), time);
        }

        void HideBanner() => bannerText.enabled = false;

        void ShowGameOver()
        {
            HideBanner();
            gameOverPanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
        }

        void Retry() => GameManager.Instance.RetryLevel(rounds.Level);

        void GoToMenu() => GameManager.Instance.LoadMenu();
    }
}
