using UnityEngine;
using UnityEngine.UI;
using TMPro; // If using TextMeshPro for text
using UnityEngine.SceneManagement; // For scene management

public class CharacterCreationManager : MonoBehaviour
{
    public TMP_InputField nameInputField; // For the name input
    public Toggle maleToggle; // Toggle for male
    public Toggle femaleToggle; // Toggle for female
    public Toggle nonBinaryToggle; // Toggle for non-binary
    public Button createButton; // Button for creating the character
    public Button cancelButton; // Button for canceling
    public Image characterAvatar; // Avatar placeholder

    public string _newGame; // Scene name for the game

    // Function called when 'Create' button is clicked
    public void OnCreateCharacter()
    {
        PlayerDataManager.CreateNewData();

        // Set name
        PlayerDataManager.PlayerData.playerName = nameInputField.text;
        
        // Set gender
        if (maleToggle.isOn)
        {
            PlayerDataManager.PlayerData.gender = PlayerData.Gender.Male;
        }
        else if (femaleToggle.isOn)
        {
            PlayerDataManager.PlayerData.gender = PlayerData.Gender.Female;
        }
        else if (nonBinaryToggle.isOn)
        {
            PlayerDataManager.PlayerData.gender = PlayerData.Gender.NonBinary;
        }

        // Save new data file
        PlayerDataManager.SaveData();
        Debug.Log("Character Created!");

        // Load the Game scene using the _newGame variable
        SceneManager.LoadScene(_newGame);
    }

    // Function called when 'Cancel' button is clicked
    public void OnCancel()
    {
        // Load the Main Menu scene
        Debug.Log("Character creation canceled.");
        SceneManager.LoadScene("Main Menu");
    }
}
