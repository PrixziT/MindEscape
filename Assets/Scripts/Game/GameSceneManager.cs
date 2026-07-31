using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private string _currentScene;

    // Loads a level scene
    // Use this or the async version only when the Game scene is already loaded.
    public void LoadLevel(string sceneName)
    {
        StartCoroutine(LoadLevelAsync(sceneName));
    }

    public IEnumerator LoadLevelAsync(string sceneName)
    {
        if (_animator)
            _animator.SetTrigger("fadeIn");

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        // Unload last scene and update reference to current scene
        if (_currentScene != null)
            SceneManager.UnloadSceneAsync(_currentScene);
        _currentScene = sceneName;

        if (_animator)
            _animator.SetTrigger("fadeOut");
    }

    // Use this to non-level scenes such as Start scene
    // or when loading the Game scene
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
