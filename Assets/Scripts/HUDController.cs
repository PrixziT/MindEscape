using UnityEngine;
using UnityEngine.UI;

public class HUDKeybindController : MonoBehaviour
{
    public GameObject JournalPanel; // Reference to Journal Panel
    public GameObject MindpadPanel; // Reference to MindPad Panel
    public GameObject MapPanel;     // Reference to Map Panel
    public GameObject ProfilePanel; // Reference to Profile Panel

    public Image JournalButton;        // Reference to Journal Button Image
    public Image MindpadButton;        // Reference to MindPad Button Image
    public Image MapButton;            // Reference to Map Button Image
    public Image ProfileButton;        // Reference to Profile Button Image

    private GameObject activePanel; // Tracks the currently active panel
    private Color defaultColor = Color.white;
    private Color activeColor = Color.yellow;

    void Update()
    {
        // Toggle Journal Panel with "J"
        if (Input.GetKeyDown(KeyCode.J))
        {
            TogglePanel(JournalPanel, JournalButton);
        }

        // Toggle MindPad Panel with "I"
        if (Input.GetKeyDown(KeyCode.I))
        {
            TogglePanel(MindpadPanel, MindpadButton);
        }

        // Toggle Map Panel with "M"
        if (Input.GetKeyDown(KeyCode.M))
        {
            TogglePanel(MapPanel, MapButton);
        }

        // Toggle Profile Panel with "P"
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePanel(ProfilePanel, ProfileButton);
        }

        // Close active panel with "Esc"
        if (Input.GetKeyDown(KeyCode.Escape) && activePanel != null)
        {
            CloseActivePanel();
        }
    }

    void TogglePanel(GameObject panel, Image buttonImage)
    {
        // Close any currently active panel
        if (activePanel != null && activePanel != panel)
        {
            CloseActivePanel();
        }

        // Toggle the requested panel
        bool isActive = panel.activeSelf;
        panel.SetActive(!isActive);

        // Update visual feedback for the button
        if (!isActive)
        {
            buttonImage.color = activeColor; // Highlight active button
            activePanel = panel;
        }
        else
        {
            buttonImage.color = defaultColor; // Reset button color
            activePanel = null;
        }
    }

    void CloseActivePanel()
    {
        if (activePanel != null)
        {
            activePanel.SetActive(false);
        }

        // Reset all button visuals
        JournalButton.color = defaultColor;
        MindpadButton.color = defaultColor;
        MapButton.color = defaultColor;
        ProfileButton.color = defaultColor;

        activePanel = null;
    }
}
