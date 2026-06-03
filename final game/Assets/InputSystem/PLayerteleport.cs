using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PLayerteleport : MonoBehaviour
{
    // Define the range for random coordinates
    public float minX = 8.09990f;
    public float maxX = 8.09990f;
    public float minY = 0.09605f;
    public float maxY = 0.09605f;
    public float minZ = 6.185913f;
    public float maxZ = 6.185913f;

    void Update()
    {
        // Check if the "Z" key is pressed
        if (Input.GetKeyDown(KeyCode.Z))
        {
            // Teleport the player to a random position
            TeleportToRandom();
        }
    }

    void TeleportToRandom()
    {
        // Generate random coordinates within the defined range
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        float randomZ = Random.Range(minZ, maxZ);

        // Move the player GameObject to the random position
        transform.position = new Vector3(randomX, randomY, randomZ);
    }
}
