using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    [Tooltip("Cursor texture (must be RGBA32, readable, and have 'Alpha is Transparency' enabled)")]
    public Texture2D cursorTexture; // Reference to the cursor image
    public Vector2 hotspot = new Vector2(0, 0); // Cursor hotspot (centered by default)

    public MonoBehaviour[] movementScripts; // Reference to movement/camera scripts to disable/enable

    private bool isCursorFree = false; // Tracks if the cursor is currently movable

    void Start()
    {
        // Set up the custom cursor
        if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, hotspot, CursorMode.ForceSoftware);
        }
        else
        {
            Debug.LogWarning("Cursor texture is not assigned. Please assign a texture in the inspector.");
        }

        UnlockCursor(); // Make the cursor visible but lock it in the center initially
        LockCursor(); // Lock it immediately after (starts locked but visible)
    }

    public void ToggleCursorState()
    {
        isCursorFree = !isCursorFree;

        if (isCursorFree)
        {
            UnlockCursor(); // Unlock and show the cursor
        }
        else
        {
            LockCursor(); // Lock and hide the cursor
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked; // Lock the cursor to the center
        Cursor.visible = false; // Make it visible while locked
        EnableMovement();
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None; // Unlock the cursor for movement
        Cursor.visible = true; // Keep it visible
        DisableMovement();
    }

    private void DisableMovement()
    {
        if (movementScripts != null)
        {
            foreach (var script in movementScripts)
            {
                script.enabled = false; // Disable each movement script
            }
        }
    }

    private void EnableMovement()
    {
        if (movementScripts != null)
        {
            foreach (var script in movementScripts)
            {
                script.enabled = true; // Enable each movement script
            }
        }
    }
}
