using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioSource hoya;

    void Update()
    {
        if (Input.GetKey(KeyCode.F))
        {
            hoya.enabled = true;
        }
        else
        {
            hoya.enabled = false;
        }

    }
}
