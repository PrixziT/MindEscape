using UnityEngine;

public class SceneSectionManager : MonoBehaviour
{
    public GameObject[] sceneSections;  // Array to hold your introduction sections
    private int currentSectionIndex = 0;  // Index to track the current section

    // Method to skip to the next section
    public void SkipToNextSection()
    {
        if (currentSectionIndex < sceneSections.Length)
        {
            // Deactivate the current section
            sceneSections[currentSectionIndex].SetActive(false);

            // Increment to the next section
            currentSectionIndex++;

            // Activate the next section if it exists
            if (currentSectionIndex < sceneSections.Length)
            {
                sceneSections[currentSectionIndex].SetActive(true);
            }
        }
    }
}
