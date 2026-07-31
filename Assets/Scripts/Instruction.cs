using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverOpenBook : MonoBehaviour
{
    public GameObject Instruction;     // UI element for instruction text
    public GameObject BookCanvas;      // Book canvas to display
    public AudioSource BookOpenSound;  // Sound effect for opening the book
    private bool isBookCanvasOpen = false; // Track if the book canvas is open

    void Start()
    {
        Instruction.SetActive(false);  // Ensure instruction text is initially hidden
        if (BookCanvas != null)
        {
            BookCanvas.SetActive(false); // Ensure the canvas is hidden at the start
        }
    }

    void OnMouseEnter()
    {
        if (!isBookCanvasOpen)         // Show instruction only if the canvas is not open
        {
            Instruction.SetActive(true);
        }
    }

    void OnMouseExit()
    {
        Instruction.SetActive(false);  // Hide instruction text when the player stops hovering
    }

    void Update()
    {
        // Open the canvas when the player presses E
        if (Instruction.activeSelf && Input.GetKeyDown(KeyCode.E) && !isBookCanvasOpen)
        {
            OpenBookCanvas();
        }

        // Close the canvas when the player presses Esc
        if (isBookCanvasOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBookCanvas();
        }
    }

    void OpenBookCanvas()
    {
        Debug.Log("Opening the book canvas...");
        if (BookCanvas != null)
        {
            BookCanvas.SetActive(true); // Show the canvas
            isBookCanvasOpen = true;   // Mark the canvas as open
        }

        if (BookOpenSound != null)     // Play the opening sound if assigned
        {
            BookOpenSound.Play();
        }
    }

    void CloseBookCanvas()
    {
        Debug.Log("Closing the book canvas...");
        if (BookCanvas != null)
        {
            BookCanvas.SetActive(false); // Hide the canvas
            isBookCanvasOpen = false;   // Mark the canvas as closed
        }
    }
}
