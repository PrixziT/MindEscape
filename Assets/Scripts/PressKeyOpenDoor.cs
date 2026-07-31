using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressKeyOpenDooAr : MonoBehaviour
{
    public GameObject Instruction; // UI for instructions
    public Animator doorAnimator; // Animator controlling the door
    public AudioSource DoorOpenSound; // Door opening sound effect
    public GameObject ThisTrigger; // Trigger to disable after opening
    private bool isPlayerNearby = false;

    void Start()
    {
        // Hide the instruction UI initially
        //Instruction.SetActive(false);
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            Instruction.SetActive(true); // Show the instruction UI
            isPlayerNearby = true; // Allow the door to be interacted with
        }
    }

    void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            Instruction.SetActive(false); // Hide the instruction UI
            isPlayerNearby = false; // Disable interaction
        }
    }

    void Update()
    {
        // Check if the player presses the key and is near the door
        if (Input.GetKeyDown(KeyCode.E) && isPlayerNearby)
        {
            OpenDoor(); // Trigger the door open animation
        }
    }

    void OpenDoor()
    {
        Instruction.SetActive(false); // Hide the instruction UI
        doorAnimator.SetTrigger("Open"); // Trigger the "Open" animation
        ThisTrigger.SetActive(false); // Disable the trigger
        DoorOpenSound.Play(); // Play the door sound effect
        isPlayerNearby = false; // Prevent re-triggering
    }
}
