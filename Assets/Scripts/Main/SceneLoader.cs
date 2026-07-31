using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public Animator transition; // Reference to the Animator controlling the transition animations
    public float transitionTime = 0.5f; // Time to wait for transition
    private bool isTransitioning = false; // Prevent multiple transitions happening at the same time

    // Update is called once per frame
    void Update()
    {
        // Check if the current scene is the first scene (index 0 or your desired scene index)
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            // When the mouse button is clicked and no transition is in progress
            if (Input.GetMouseButtonDown(0) && !isTransitioning)
            {
                LoadNextScene(); // Load the next scene
            }
        }
    }

    // Function to trigger loading of the next scene
    public void LoadNextScene()
    {
        StartCoroutine(LoadScene(SceneManager.GetActiveScene().buildIndex + 1)); // Load the scene with the next build index
    }

    // Coroutine to handle the scene loading process
    IEnumerator LoadScene(int sceneIndex)
    {
        isTransitioning = true; // Set transitioning state to prevent multiple triggers

        // Trigger the transition animation (Fade_In -> Fade_Out)
        transition.SetTrigger("Start");

        // Wait for the transition time to complete the animation
        yield return new WaitForSeconds(transitionTime);

        // Load the next scene
        SceneManager.LoadScene(sceneIndex);

        isTransitioning = false; // Reset transitioning state
    }
}
