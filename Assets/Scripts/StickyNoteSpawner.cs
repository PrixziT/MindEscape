using UnityEngine;
using UnityEngine.UI; // Required for UI components

public class StickyNoteSpawner : MonoBehaviour
{
    public GameObject stickyNotePrefab; // Prefab of the sticky note
    public Transform parentTransform;  // Parent container (optional)

    public Vector2 initialPosition = new Vector2(0, 0); // Position for the first sticky note
    public Vector2 offset = new Vector2(100, 0);       // Offset for each new note

    private int noteCount = 0; // Keeps track of how many sticky notes are spawned

    void Start()
    {
        if (stickyNotePrefab == null)
        {
            Debug.LogError("Sticky Note Prefab is not assigned!");
        }
        if (parentTransform == null)
        {
            Debug.LogError("Parent Transform is not assigned!");
        }
    }

    public void SpawnStickyNote()
    {
        if (stickyNotePrefab != null && parentTransform != null)
        {
            // Calculate the position for the new sticky note
            Vector2 newPosition = initialPosition + (offset * noteCount);

            // Instantiate the sticky note
            GameObject newStickyNote = Instantiate(stickyNotePrefab, parentTransform);

            // Set the position of the sticky note
            RectTransform rectTransform = newStickyNote.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = newPosition;
            }
            else
            {
                Debug.LogError("Sticky Note Prefab does not have a RectTransform component!");
            }

            // Make the sticky note draggable (optional)
            if (newStickyNote.GetComponent<Draggable>() == null)
            {
                newStickyNote.AddComponent<Draggable>();
            }

            noteCount++; // Increment the counter
        }
    }
}
