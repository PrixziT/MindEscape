using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public GameObject loadingPanel;        // Reference to the loading panel UI
    public Slider slider;                  // Reference to the slider (progress bar)
    public Text tipText;                   // Reference to the Text UI for displaying tips
    public string[] tips;                  // Array for storing multiple tips
    public float minimumLoadingTime = 5f;  // The minimum time (in seconds) for the loading screen
    public float delayBeforeActivation = 2f; // Delay before the next scene activates
    public int sceneIndex = 2;             // Set this to the Main Menu scene index (2)

    void Start()
    {
        // Randomize the seed based on the system clock to ensure randomness
        Random.InitState(System.DateTime.Now.Millisecond);

        // Randomly choose a tip from the array and display it
        if (tips.Length > 0 && tipText != null)
        {
            int randomIndex = Random.Range(0, tips.Length);
            tipText.text = tips[randomIndex];
            Debug.Log("Random Tip Index: " + randomIndex);  // Log the index for debugging
        }

        // Start loading the Main Menu scene automatically
        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    IEnumerator LoadAsynchronously(int sceneIndex)
    {
        // Start loading the scene asynchronously
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;  // Prevent automatic scene activation

        float elapsedTime = 0f;

        // Activate the loading panel (optional)
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        // Continue until the scene is fully loaded and the minimum loading time has passed
        while (!operation.isDone && elapsedTime < minimumLoadingTime)
        {
            // Calculate the progress (operation.progress caps at 0.9f)
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Update the slider based on both the loading progress and elapsed time
            slider.value = Mathf.Min(progress, elapsedTime / minimumLoadingTime);

            // Increment the elapsed time by the time since the last frame
            elapsedTime += Time.deltaTime;

            // Yield until the next frame
            yield return null;
        }

        // Optional: Add a delay before activating the next scene
        yield return new WaitForSeconds(delayBeforeActivation);

        // Once the delay has passed, activate the next scene
        operation.allowSceneActivation = true;
    }
}
