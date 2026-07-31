using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    CharacterController playerController;
    Transform playerTrans;
    // Start is called before the first frame update
    void Start()
    {
        playerController = GetComponent<CharacterController>();
        playerTrans = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        float leftRight = Input.GetAxis("Horizontal") * .1f;//AD
        float forwardBackward = Input.GetAxis("Vertical") * .1f;//WS
        playerController.Move(playerTrans.TransformDirection(new Vector3(leftRight, 0, forwardBackward)));
    }
}
