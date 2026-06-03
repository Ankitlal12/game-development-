using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Interactive : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject objectToShowMessage;
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private string messageToDisplay = "hello";

    private bool canDisplayMessage = false;

    void Update()
    {
        // Check if the player is near the object and if the "T" key is pressed
        if (canDisplayMessage && Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log(messageToDisplay);
            // You can display the message using UI, dialogue system, etc. instead of Debug.Log
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the player
        if (other.gameObject == player)
        {
            // Check if the player is within the interaction distance
            if (Vector3.Distance(transform.position, player.transform.position) <= interactionDistance)
            {
                canDisplayMessage = true;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Check if the colliding object is the player
        if (other.gameObject == player)
        {
            canDisplayMessage = false;
        }
    }

    // Draw a gizmo to visualize the interaction distance
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}





