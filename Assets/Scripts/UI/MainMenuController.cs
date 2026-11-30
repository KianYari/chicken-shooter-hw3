using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenShooter
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] Button newGameButton;
        [SerializeField] Button quitButton;

        void OnEnable()
        {
            newGameButton.onClick.AddListener(NewGame);
            quitButton.onClick.AddListener(Quit);
        }

        void OnDisable()
        {
            newGameButton.onClick.RemoveListener(NewGame);
            quitButton.onClick.RemoveListener(Quit);
        }

        void Start() => EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);

        void NewGame() => GameManager.Instance.StartNewGame();

        void Quit() => Application.Quit();
    }
}
