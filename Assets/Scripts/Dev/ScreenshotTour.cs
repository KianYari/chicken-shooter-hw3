// Only compiled into the local macOS player made by "Build macOS Screenshot Player", never into the release build.
#if SCREENSHOT_TOUR
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace ChickenShooter.Dev
{
    // Plays through the game on its own and saves the pictures used in the report.
    public class ScreenshotTour : MonoBehaviour
    {
        string folder;
        Keyboard keyboard;
        bool autoPlay;

        [RuntimeInitializeOnLoadMethod]
        static void Create()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-tour");
            if (i < 0 || i + 1 >= args.Length) return;

            var tour = new GameObject("ScreenshotTour").AddComponent<ScreenshotTour>();
            tour.folder = args[i + 1];
            DontDestroyOnLoad(tour.gameObject);
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(folder);
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();

            yield return new WaitForSeconds(2f);
            yield return Shot("menu");

            GameManager.Instance.StartNewGame();
            yield return new WaitForSeconds(1f);
            yield return Shot("level1_intro");
            autoPlay = true;
            yield return new WaitForSeconds(7f);
            yield return Shot("level1_round1");
            yield return SkipToRound(3);
            yield return new WaitForSeconds(6f);
            yield return Shot("level1_asteroids");
            yield return SkipToLevelEnd();
            yield return Shot("level1_complete");

            yield return new WaitWhile(() => SceneManager.GetActiveScene().name == "Level1");
            GameManager.Instance.Stats.UpgradePower();
            yield return new WaitForSeconds(9f);
            yield return Shot("level2_round1");
            autoPlay = false;
            Press();
            yield return new WaitForSeconds(0.3f);
            Press(Key.X);
            yield return new WaitUntil(() => FindAnyObjectByType<Missile>() != null);
            yield return new WaitWhile(() => FindAnyObjectByType<Missile>() != null);
            yield return new WaitForSeconds(0.12f);
            yield return Shot("level2_missile");
            autoPlay = true;
            yield return SkipToRound(4);
            yield return new WaitForSeconds(6f);
            yield return Shot("level2_asteroids");

            SceneManager.LoadScene("Level3");
            yield return null;
            GameManager.Instance.Stats.UpgradePower();
            GameManager.Instance.Stats.UpgradePower();
            yield return new WaitForSeconds(8.5f);
            yield return Shot("level3_round1");
            yield return new WaitUntil(DiverInView);
            yield return Shot("level3_dive");

            autoPlay = false;
            Press();
            PlayerStats stats = GameManager.Instance.Stats;
            while (stats.Lives > 0) stats.TakeHit();
            yield return new WaitForSeconds(1f);
            yield return Shot("game_over");
            Application.Quit();
        }

        void Update()
        {
            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (!autoPlay || player == null) return;

            // The tour only takes pictures, so the ship cannot be hurt.
            player.GetComponent<Collider2D>().enabled = false;

            float targetX = 0f, best = float.MaxValue;
            foreach (Hazard hazard in Hazard.Active)
            {
                if (hazard is Egg || hazard.transform.position.y > 6f) continue;
                float distance = Mathf.Abs(hazard.transform.position.x - player.transform.position.x);
                if (distance >= best) continue;
                best = distance;
                targetX = hazard.transform.position.x;
            }

            float offset = targetX - player.transform.position.x;
            if (Mathf.Abs(offset) < 0.25f) Press(Key.Space);
            else Press(Key.Space, offset > 0f ? Key.D : Key.A);
        }

        void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

        IEnumerator SkipToRound(int round)
        {
            RoundManager rounds = FindAnyObjectByType<RoundManager>();
            Time.timeScale = 6f;
            while (rounds.CurrentRound < round)
            {
                ClearScreen();
                yield return null;
            }

            Time.timeScale = 1f;
        }

        IEnumerator SkipToLevelEnd()
        {
            bool done = false;
            FindAnyObjectByType<RoundManager>().LevelCompleted += _ => done = true;
            Time.timeScale = 6f;
            while (!done)
            {
                ClearScreen();
                yield return null;
            }

            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.8f);
        }

        static bool DiverInView()
        {
            foreach (Hazard hazard in Hazard.Active)
            {
                if (hazard is Chicken chicken && chicken.CurrentState == Chicken.State.Diving &&
                    chicken.transform.position.y < -0.5f && chicken.transform.position.y > -3f) return true;
            }

            return false;
        }

        static void ClearScreen()
        {
            for (int i = Hazard.Active.Count - 1; i >= 0; i--) Hazard.Active[i].HitByBomb();
        }

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
            yield return null;
            Debug.Log("Saved " + name);
        }
    }
}
#endif
