using System;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] protected GameMenuUI _gameMenuUI;

    [Header("HUD")]
    [SerializeField] private PlayerBox _playerBox;
    [SerializeField] private GameObject _energyDisplay;

    [Header("Pages")]
    [SerializeField] private GameObject _pageBackground;
    [SerializeField] private UserProfile _userProfilePage;
    [SerializeField] private GameObject _mapPage;
    [field: SerializeField] public MindPad MindPad { get; private set; }
    [SerializeField] private GameObject _journalPage;

    [Header("Close Page Buttons")]
    [SerializeField] private PlayerBox _closeUserProfileButton;
    [SerializeField] private Button _closeMapButton;
    [SerializeField] private Button _closeMindPadButton;
    [SerializeField] private Button _closeJournalButton;

    public bool GameMenuVisible { get => _gameMenuUI.gameObject.activeSelf; }
    public bool AnyPageVisible { get => _pageBackground.gameObject.activeInHierarchy; }

    private Action<bool> _lastShowAction;

    private void Awake()
    {
        _gameMenuUI.OnGameMenuHidden.AddListener(() => _gameManager.PauseGame(false));
    }

    #region Show/Hide

    public void ShowGameMenu(bool show)
    {
        _gameMenuUI.Show(show);
    }

    public void HideLastShownPage()
    {
        _lastShowAction(false);
    }

    public void ShowUserProfilePage(bool show)
    {
        _pageBackground.SetActive(show);
        _userProfilePage.gameObject.SetActive(show);
        _closeUserProfileButton.gameObject.SetActive(show);

        _lastShowAction = ShowUserProfilePage;
    }

    public void ShowMapPage(bool show)
    {
        _pageBackground.SetActive(show);
        _mapPage.SetActive(show);
        _closeMapButton.gameObject.SetActive(show);

        _lastShowAction = ShowMapPage;
    }

    public void ShowMindPadPage(bool show)
    {
        _pageBackground.SetActive(show);
        MindPad.gameObject.SetActive(show);
        _closeMindPadButton.gameObject.SetActive(show);

        _lastShowAction = ShowMindPadPage;
    }

    public void ShowJournalPage(bool show)
    {
        _pageBackground.SetActive(show);
        _journalPage.SetActive(show);
        _closeJournalButton.gameObject.SetActive(show);

        _lastShowAction = ShowJournalPage;
    }

    #endregion

    public void UpdateAll()
    {
        UpdatePlayerBox();
        UpdateUserProfile();
    }

    public void UpdatePlayerBox()
    {
        PlayerData data = PlayerDataManager.PlayerData;
        _playerBox.SetName(data.playerName);
        _closeUserProfileButton.SetName(data.playerName);
    }

    public void UpdateUserProfile()
    {
        PlayerData data = PlayerDataManager.PlayerData;
        _userProfilePage.SetName(data.playerName);
    }
}
