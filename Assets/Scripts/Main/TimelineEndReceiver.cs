using UnityEngine;
using UnityEngine.SceneManagement;

public class TimelineEndReceiver : MonoBehaviour
{
    // Function called when the signal is triggered
    public void OnTimelineEnd()
    {
        // Load the next scene (set your scene name here)
        SceneManager.LoadScene("Game"); // Replace with your next scene's name
    }
}
