using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gunsound : MonoBehaviour
{
    public AudioSource footstepsSound;

    void Update()
    {
        if (Input.GetKey(KeyCode.Q)||Input.GetKey(KeyCode.Mouse1))
        {
            footstepsSound.enabled = true;
        }
        else
        {
            footstepsSound.enabled = false;
        }

    }
}

