using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChickenShooter
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] Button newGameButton;
        [SerializeField] Button continueButton;
        [SerializeField] Button quitButton;
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider effectsSlider;
        [SerializeField] AudioClip music;

        void OnEnable()
        {
            newGameButton.onClick.AddListener(NewGame);
            continueButton.onClick.AddListener(Continue);
            quitButton.onClick.AddListener(Quit);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        }

        void OnDisable()
        {
            newGameButton.onClick.RemoveListener(NewGame);
            continueButton.onClick.RemoveListener(Continue);
            quitButton.onClick.RemoveListener(Quit);
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
            effectsSlider.onValueChanged.RemoveListener(SetEffectsVolume);
        }

        void Start()
        {
            GameManager game = GameManager.Instance;
            game.Audio.PlayMusic(music);
            musicSlider.SetValueWithoutNotify(game.Audio.MusicVolume);
            effectsSlider.SetValueWithoutNotify(game.Audio.EffectsVolume);

            // Continue only works when there is a save to continue from.
            continueButton.interactable = game.CanContinue;
            Button first = continueButton.interactable ? continueButton : newGameButton;
            EventSystem.current.SetSelectedGameObject(first.gameObject);
        }

        void NewGame() => GameManager.Instance.StartNewGame();

        void Continue() => GameManager.Instance.ContinueGame();

        void SetMusicVolume(float value) => GameManager.Instance.Audio.MusicVolume = value;

        void SetEffectsVolume(float value) => GameManager.Instance.Audio.EffectsVolume = value;

        void Quit() => Application.Quit();
    }
}
