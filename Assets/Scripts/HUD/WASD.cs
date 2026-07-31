using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WASD : MonoBehaviour
{
    [SerializeField]
    GameObject WASDHUD;
    [SerializeField]
    GameObject Profile;
    // Start is called before the first frame update
    void Start()
    {
        WASDHUD.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            WASDHUD.SetActive(false);
            Profile.SetActive(true);
        }
    }
}
