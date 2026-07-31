using System.Collections;
using UnityEngine;

[RequireComponent(typeof(GameSceneManager))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameSceneManager GameSceneManager { get; private set; }
    [field: SerializeField] public GameUI GameUI { get; private set; }
    [field: SerializeField] public CustomCursor CustomCursor { get; private set; }

    [Header("Initial Data")]
    [SerializeField] private Transform _spawnTransform;
    [SerializeField] private string _initialScene = "MainBuilding";

    [Header("Prefabs")]
    [SerializeField] FpsController _playerPrefab;
    [SerializeField] private Instructions _instructionsPrefab;

    public FpsController Player { get; private set; }

    // State
    public string Scene { get; set; }
    public int CaseNumber { get; set; }
    public bool InTutorial { get; set; }

    private void Awake()
    {
        // Assign references
        Instance = this;
        GameSceneManager = GetComponent<GameSceneManager>();

        Settings.LoadAndApply();
    }

    private void Update()
    {
        UpdateUIInputs();
    }

    // Start is called before the first frame update
    IEnumerator Start()
    {
        // Load data automatically if started from this scene
        PlayerData data = PlayerDataManager.PlayerData;
        if (data == null)
        {
            PlayerDataManager.LoadData();
            data = PlayerDataManager.PlayerData;
        }

        GameUI.UpdateAll();

        if (data.caseNumber == 0)
        {
            InTutorial = true;

            yield return GameSceneManager.LoadLevelAsync(_initialScene);
            Scene = _initialScene;
            SpawnPlayer(_spawnTransform.position, _spawnTransform.rotation);

            // Load instructions
            var instructions = Instantiate(_instructionsPrefab);
            instructions.Initialize(Player.transform);
        }
        else
        {
            if (data.scene != null)
            {
                yield return GameSceneManager.LoadLevelAsync(data.scene);
                SpawnPlayer(
                    new Vector3(data.playerPositionX, data.playerPositionY, data.playerPositionZ),
                    Quaternion.Euler(data.playerRotationX, data.playerRotationY, data.playerRotationZ));
            }
        }
        CustomCursor.movementScripts = new[] { Player.GetComponent<FpsController>() };

        // TODO: Implement other case start logic here
    }

    public void SpawnPlayer(Vector3 position, Quaternion rotation)
    {
        Player = Instantiate(_playerPrefab, position, rotation);
        Player.transform.rotation = rotation;
    }

    public void TeleportPlayer(Vector3 position, Quaternion rotation)
    {
        Player.transform.SetPositionAndRotation(position, rotation);
    }

    private void UpdateUIInputs()
    {
        if (InTutorial)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameUI.GameMenuVisible)
            {
                GameUI.ShowGameMenu(false);
                PauseGame(false);
            }
            else if (GameUI.AnyPageVisible)
            {
                GameUI.HideLastShownPage();
                PauseGame(false);
            }
            else
            {
                GameUI.ShowGameMenu(true);
                PauseGame(true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
        {
            if (!GameUI.GameMenuVisible && !GameUI.AnyPageVisible)
            {
                CustomCursor.ToggleCursorState();
            }
        }
    }

    public void PauseGame(bool pause)
    {
        Player.lockControls = pause;
        Time.timeScale = pause ? 0f : 1f;

        if (pause)
            CustomCursor.UnlockCursor();
        else
            CustomCursor.LockCursor();
    }

    public void SaveGame()
    {
        // Position
        PlayerDataManager.PlayerData.playerPositionX = Player.transform.position.x;
        PlayerDataManager.PlayerData.playerPositionY = Player.transform.position.y;
        PlayerDataManager.PlayerData.playerPositionZ = Player.transform.position.z;

        // Rotation
        Vector3 rotation = Player.transform.eulerAngles;
        PlayerDataManager.PlayerData.playerRotationX = rotation.x;
        PlayerDataManager.PlayerData.playerRotationY = rotation.y;
        PlayerDataManager.PlayerData.playerRotationZ = rotation.z;

        PlayerDataManager.PlayerData.scene = Scene;
        PlayerDataManager.PlayerData.caseNumber = CaseNumber;

        PlayerDataManager.SaveData();
    }
}
