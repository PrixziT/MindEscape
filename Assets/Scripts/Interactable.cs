using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    Outline outline;
    public string message; // Prompt message (e.g., "Press E to interact")
    public UnityEvent onInteraction; // UnityEvent for customizable interactions

    public bool isBook = false; // Check if this object is a book
    public bool isBoard = false; // Check if this object is a board
    public bool isCasefile = false; // Check if this object is a casefile

    // Canvas and sound for books
    public GameObject bookCanvas;
    public AudioSource bookOpenSound;
    private bool isBookCanvasOpen = false;

    // Canvas and sound for boards
    public GameObject boardCanvas;
    public AudioSource boardOpenSound;
    private bool isBoardCanvasOpen = false;

    // Canvas and sound for casefiles
    public GameObject casefileCanvas;
    public AudioSource casefileOpenSound;
    private bool isCasefileCanvasOpen = false;

    void Start()
    {
        outline = GetComponent<Outline>();
        DisableOutline(); // Disable the outline initially

        // Ensure canvases are hidden initially
        if (bookCanvas != null) bookCanvas.SetActive(false);
        if (boardCanvas != null) boardCanvas.SetActive(false);
        if (casefileCanvas != null) casefileCanvas.SetActive(false);
    }

    void Update()
    {
        // Close the book canvas if Esc is pressed
        if (isBookCanvasOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCanvas(bookCanvas, ref isBookCanvasOpen);
        }

        // Close the board canvas if Esc is pressed
        if (isBoardCanvasOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCanvas(boardCanvas, ref isBoardCanvasOpen);
        }

        // Close the casefile canvas if Esc is pressed
        if (isCasefileCanvasOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCanvas(casefileCanvas, ref isCasefileCanvasOpen);
        }
    }

    public void Interact()
    {
        onInteraction.Invoke(); // Invoke any UnityEvents you may have assigned

        if (isBook)
        {
            OpenCanvas(bookCanvas, bookOpenSound, ref isBookCanvasOpen);
        }
        else if (isBoard)
        {
            OpenCanvas(boardCanvas, boardOpenSound, ref isBoardCanvasOpen);
        }
        else if (isCasefile)
        {
            OpenCanvas(casefileCanvas, casefileOpenSound, ref isCasefileCanvasOpen);
        }
    }

    void OpenCanvas(GameObject canvas, AudioSource sound, ref bool isCanvasOpen)
    {
        Debug.Log($"Opening {canvas.name}...");

        // Display the canvas if assigned
        if (canvas != null)
        {
            canvas.SetActive(true);
            isCanvasOpen = true;
        }

        // Play sound effect if assigned
        if (sound != null)
        {
            sound.Play();
        }
    }

    void CloseCanvas(GameObject canvas, ref bool isCanvasOpen)
    {
        Debug.Log($"Closing {canvas.name}...");

        // Hide the canvas
        if (canvas != null)
        {
            canvas.SetActive(false);
            isCanvasOpen = false;
        }
    }

    public void DisableOutline()
    {
        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    public void EnableOutline()
    {
        if (outline != null)
        {
            outline.enabled = true;
        }
    }
}
    