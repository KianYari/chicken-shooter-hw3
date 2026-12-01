using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ChickenShooter
{
    // The pause menu only offers resume and main menu. There is no restart or manual save,
    // so the penalty for losing cannot be avoided.
    public class PauseController : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] RoundManager rounds;
        [SerializeField] PlayerInputReader player;
        [SerializeField] GameObject panel;
        [SerializeField] Button resumeButton;
        [SerializeField] Button menuButton;

        InputAction pause;
        bool allowed = true;

        public bool IsPaused { get; private set; }

        void Awake() => pause = actions.FindActionMap("Menu", true).FindAction("Pause", true);

        void OnEnable()
        {
            pause.performed += Toggle;
            pause.actionMap.Enable();
            GameManager.Instance.Stats.Died += Forbid;
            rounds.GameWon += Forbid;
            resumeButton.onClick.AddListener(Resume);
            menuButton.onClick.AddListener(GoToMenu);
            panel.SetActive(false);
        }

        void OnDisable()
        {
            pause.performed -= Toggle;
            pause.actionMap.Disable();
            GameManager.Instance.Stats.Died -= Forbid;
            rounds.GameWon -= Forbid;
            resumeButton.onClick.RemoveListener(Resume);
            menuButton.onClick.RemoveListener(GoToMenu);

            // Never leave the next scene frozen.
            if (IsPaused) Time.timeScale = 1f;
        }

        public void Resume() => SetPaused(false);

        void Toggle(InputAction.CallbackContext context)
        {
            if (allowed) SetPaused(!IsPaused);
        }

        void Forbid()
        {
            SetPaused(false);
            allowed = false;
        }

        void SetPaused(bool paused)
        {
            if (IsPaused == paused) return;

            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            panel.SetActive(paused);
            // Stops the ship from reacting, in particular from launching a missile.
            player.enabled = !paused;
            if (paused) EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }

        void GoToMenu() => GameManager.Instance.LoadMenu();
    }
}
