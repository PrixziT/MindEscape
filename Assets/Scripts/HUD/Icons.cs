using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Icons : MonoBehaviour
{
    [SerializeField]
    GameObject ProfileHUD;
    [SerializeField]
    GameObject MindPadHUD;
    [SerializeField]
    GameObject MapHUD;
    [SerializeField]
    GameObject JournalHUD;
    [SerializeField]
    GameObject InstructionsHUD;

    
    // Start is called before the first frame update
    void Start()
    {
        ProfileHUD.SetActive(false);
        MapHUD.SetActive(false);
        JournalHUD.SetActive(false);
        MindPadHUD.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenProfile()
    {
        if(!InstructionsHUD.activeSelf)
        {
            ProfileHUD.SetActive(true);
        }
        Debug.Log("Profile");
    }

    public void CloseProfile()
    {
        if(!InstructionsHUD.activeSelf)
        {
            ProfileHUD.SetActive(false);
        }
    }
    public void OpenMindPad()
    {
        if (!InstructionsHUD.activeInHierarchy)
        {
            MindPadHUD.SetActive(true);
        }
    }

    public void CloseMindPad()
    {
        if (!InstructionsHUD.activeSelf)
        {
            MindPadHUD.SetActive(false);
        }
    }

    public void OpenMap()
    {
        if (!InstructionsHUD.activeSelf)
        {
            MapHUD.SetActive(true);
        }
    }

    public void CloseMap()
    {
        if (!InstructionsHUD.activeSelf)
        {
            MapHUD.SetActive(false);
        }
    }
    public void OpenJournal()
    {
        if (!InstructionsHUD.activeSelf)
        {
            JournalHUD.SetActive(true);
        }
    }
    public void CloseJournal()
    {
        if (!InstructionsHUD.activeSelf)
        {
            JournalHUD.SetActive(false);
        }
    }
}
