using UnityEngine;
using TMPro;

public class InstructionManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private GameObject arrowPointer;
    [SerializeField] private Transform doorTrigger; // Reference to door location

    private int currentStep = 0; // Track dialogue progression

    private string[] instructions = new string[]
    {
        "Dr. Arceli is waiting for you in the room ahead. Look for the door with the arrow and start your journey.",
        "Great! You've reached the door. Now, enter and explore the room.",
        "Well done! The next objective awaits you."
    };

    private bool hasReachedDoor = false;

    void Start()
    {
        ShowInstructions(); 
    }

    void ShowInstructions()
    {
        instructionText.text = instructions[currentStep]; // Show current dialogue
        instructionPanel.SetActive(true);
        arrowPointer.SetActive(currentStep == 0); // Show arrow only in first step
    }

    public void ProceedToNextInstruction()
    {
        if (currentStep < instructions.Length - 1)
        {
            currentStep++;
            ShowInstructions();
        }
        else
        {
            instructionPanel.SetActive(false); // Hide instructions when finished
        }
    }

    void Update()
    {
        if (!hasReachedDoor && Vector3.Distance(transform.position, doorTrigger.position) < 2f)
        {
            hasReachedDoor = true;
            ProceedToNextInstruction();
        }
    }
}
