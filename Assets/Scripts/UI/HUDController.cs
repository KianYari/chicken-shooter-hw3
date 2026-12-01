using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenShooter
{
    // Shows the game state and the end screens. It only listens to events and never changes the gameplay itself,
    // apart from the buttons of the game over and victory panels.
    public class HUDController : MonoBehaviour
    {
        [SerializeField] RoundManager rounds;

        [Header("Status")]
        [SerializeField] Text roundText;
        [SerializeField] Text scoreText;
        [SerializeField] Text missileText;
        [SerializeField] Text powerText;
        [SerializeField] Image[] lifeIcons;
        [SerializeField] RectTransform foodFill;
        [SerializeField] Text foodText;
        [SerializeField] Text bannerText;
        [SerializeField] float bannerTime = 1.8f;

        [Header("Boss")]
        [SerializeField] GameObject bossPanel;
        [SerializeField] RectTransform bossFill;
        [SerializeField] Text bossNameText;

        [Header("Game over")]
        [SerializeField] GameObject gameOverPanel;
        [SerializeField] Button retryButton;
        [SerializeField] Button menuButton;
        [SerializeField] AudioClip gameOverSound;

        [Header("Victory")]
        [SerializeField] GameObject victoryPanel;
        [SerializeField] Text victoryScoreText;
        [SerializeField] Button victoryMenuButton;
        [SerializeField] AudioClip victorySound;

        PlayerStats stats;
        Boss boss;

        void OnEnable()
        {
            stats = GameManager.Instance.Stats;
            stats.LivesChanged += ShowLives;
            stats.ScoreChanged += ShowScore;
            stats.MissilesChanged += ShowMissiles;
            stats.PowerChanged += ShowPower;
            stats.FoodChanged += ShowFood;
            stats.Died += ShowGameOver;
            rounds.RoundStarted += ShowRound;
            rounds.BossStarted += ShowBoss;
            rounds.LevelCompleted += ShowLevelCompleted;
            rounds.GameWon += ShowVictory;
            retryButton.onClick.AddListener(Retry);
            menuButton.onClick.AddListener(GoToMenu);
            victoryMenuButton.onClick.AddListener(GoToMenu);

            // The stats came from the previous scene, so draw them once.
            ShowLives(stats.Lives);
            ShowScore(stats.Score);
            ShowMissiles(stats.Missiles);
            ShowPower(stats.PowerLevel);
            ShowFood(stats.Food);
            bossPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            victoryPanel.SetActive(false);
        }

        void OnDisable()
        {
            stats.LivesChanged -= ShowLives;
            stats.ScoreChanged -= ShowScore;
            stats.MissilesChanged -= ShowMissiles;
            stats.PowerChanged -= ShowPower;
            stats.FoodChanged -= ShowFood;
            stats.Died -= ShowGameOver;
            rounds.RoundStarted -= ShowRound;
            rounds.BossStarted -= ShowBoss;
            rounds.LevelCompleted -= ShowLevelCompleted;
            rounds.GameWon -= ShowVictory;
            retryButton.onClick.RemoveListener(Retry);
            menuButton.onClick.RemoveListener(GoToMenu);
            victoryMenuButton.onClick.RemoveListener(GoToMenu);
            if (boss != null) boss.HealthChanged -= ShowBossHealth;
        }

        void ShowLives(int lives)
        {
            for (int i = 0; i < lifeIcons.Length; i++) lifeIcons[i].enabled = i < lives;
        }

        void ShowScore(int score) => scoreText.text = $"SCORE  {score}";

        void ShowMissiles(int missiles) => missileText.text = $"MISSILES  {missiles}";

        void ShowPower(int power) => powerText.text = $"POWER  {power} / {PlayerStats.MaxPower}";

        void ShowFood(int food)
        {
            foodFill.anchorMax = new Vector2((float)food / PlayerStats.FoodGoal, 1f);
            foodText.text = $"FOOD  {food} / {PlayerStats.FoodGoal}";
        }

        void ShowRound(int round, int total)
        {
            roundText.text = $"Level {rounds.Level.levelNumber} - Round {round}";
            string title = round == 1 ? $"{rounds.Level.title}\n" : "";
            ShowBanner($"{title}Round {round} / {total}", bannerTime);
        }

        void ShowBoss(Boss newBoss)
        {
            boss = newBoss;
            boss.HealthChanged += ShowBossHealth;
            bossNameText.text = boss.Data.bossName;
            bossPanel.SetActive(true);
            ShowBossHealth(boss.HealthFraction);
            ShowBanner($"WARNING\n{boss.Data.bossName}", bannerTime);
        }

        void ShowBossHealth(float fraction)
        {
            bossFill.anchorMax = new Vector2(fraction, 1f);
            if (fraction > 0f) return;

            boss.HealthChanged -= ShowBossHealth;
            bossPanel.SetActive(false);
        }

        void ShowLevelCompleted(LevelDataSO level)
        {
            string message = GameManager.Instance.IsLastLevel(level)
                ? "The Emperor has fallen!"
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

        void ShowGameOver() => ShowEndScreen(gameOverPanel, retryButton, gameOverSound);

        void ShowVictory()
        {
            victoryScoreText.text = $"FINAL SCORE  {stats.Score}";
            ShowEndScreen(victoryPanel, victoryMenuButton, victorySound);
        }

        void ShowEndScreen(GameObject panel, Button first, AudioClip sound)
        {
            HideBanner();
            bossPanel.SetActive(false);
            panel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(first.gameObject);
            GameManager.Instance.Audio.StopMusic();
            GameManager.Instance.Audio.Play(sound);
        }

        void Retry() => GameManager.Instance.RetryLevel(rounds.Level);

        void GoToMenu() => GameManager.Instance.LoadMenu();
    }
}
