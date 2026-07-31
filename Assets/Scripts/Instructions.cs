using System.Collections;
using UnityEngine;

public class Instructions : MonoBehaviour
{
    [SerializeField] private GameObject _advanceButton;
    [SerializeField] private GameObject[] _panels;
    private int _progress;

    // Movement tracking used during wasd tutorial
    private Transform _playerTransform;
    [SerializeField] private float _minDistance = 3f;

    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
        AdvanceProgress();
    }

    private void ShowCorrespondingPanel()
    {
        if (_progress > 0)
        {
            GameObject previousPanel = _panels[_progress - 1];
            if (previousPanel != null)
                previousPanel.SetActive(false);
        }

        if (_progress < _panels.Length)
        {
            GameObject nextPanel = _panels[_progress];
            if (nextPanel != null)
                nextPanel.SetActive(true);
        }
    }

    public void AdvanceProgress()
    {
        ShowCorrespondingPanel();
        switch (_progress++)
        {
            case 0:
                StartCoroutine(CheckMovementRoutine());
                break;
            case 1:
                GameManager.Instance.PauseGame(true);
                _advanceButton.SetActive(true);
                break;
            case 2:
                GameManager.Instance.GameUI.ShowUserProfilePage(true);
                break;
            case 3:
                GameManager.Instance.GameUI.ShowUserProfilePage(false);
                break;
            case 5:
                GameManager.Instance.GameUI.ShowJournalPage(true);
                break;
            case 6:
                GameManager.Instance.GameUI.ShowJournalPage(false);
                break;
            case 7:
                GameManager.Instance.GameUI.ShowMindPadPage(true);
                GameManager.Instance.GameUI.MindPad.SwitchToIloTab();
                break;
            case 8:
                GameManager.Instance.GameUI.MindPad.SwitchToInstructionsTab();
                break;
            case 9:
                GameManager.Instance.GameUI.MindPad.SwitchToToDoListTab();
                break;
            case 10:
                GameManager.Instance.GameUI.MindPad.SwitchToItemsTab();
                break;
            case 11:
                GameManager.Instance.GameUI.ShowMindPadPage(false);
                break;
            case 12:
                GameManager.Instance.GameUI.ShowMapPage(true);
                break;
            case 13:
                GameManager.Instance.GameUI.ShowMapPage(false);
                _advanceButton.SetActive(false);
                GameManager.Instance.PauseGame(false);
                GameManager.Instance.InTutorial = false;
                GameManager.Instance.CaseNumber = 1;
                Destroy(this);
                break;
        }
    }

    private IEnumerator CheckMovementRoutine()
    {
        Vector3 initialPosition = _playerTransform.position;
        float _minDistanceSqr = _minDistance * _minDistance;

        // Poll until player moves far from initial position
        while ((initialPosition - _playerTransform.position).sqrMagnitude < _minDistanceSqr)
        {
            yield return new WaitForSeconds(0.1f);
        }

        AdvanceProgress();
    }
}
