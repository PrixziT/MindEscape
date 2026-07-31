using UI;
using UnityEngine;
using UnityEngine.Events;

namespace UI
{
    public class GameMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject _mainMenu;
        [SerializeField] private SettingsUI _settingsUI;

        public UnityEvent OnGameMenuHidden { get; } = new UnityEvent();

        public void Show(bool show)
        {
            _mainMenu.SetActive(show);
            _settingsUI.gameObject.SetActive(false);
            gameObject.SetActive(show);
        }

        public void Resume()
        {
            gameObject.SetActive(false);
            if (GameManager.Instance.InTutorial)
                return;

            GameManager.Instance.PauseGame(false);
        }

        public void SaveGame()
        {
            GameManager.Instance.SaveGame();
        }

        public void ShowSettings(bool show)
        {
            _settingsUI.Show(show);
            _mainMenu.SetActive(!show);
        }

        public void LeaveGame()
        {
            Time.timeScale = 1f;
            GameManager.Instance.GameSceneManager.LoadScene("Main Menu");
        }
    }
}
