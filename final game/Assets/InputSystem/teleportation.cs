using UnityEngine;

public class teleportation : MonoBehaviour
{
    public Transform fixedStartingPoint; // Reference to the fixed starting point

    private Transform playerTransform; // Reference to the player's transform

    private void Start()
    {
        // Find the player GameObject and get its transform
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player GameObject not found!");
        }
    }

    private void Update()
    {
        // Example: Pressing "E" to teleport the player to the fixed starting point
        if (Input.GetKeyDown(KeyCode.E))
        {
            TeleportPlayerToFixedStartingPoint();
        }
    }

    private void TeleportPlayerToFixedStartingPoint()
    {
        // Teleport the player to the fixed starting point
        if (playerTransform != null && fixedStartingPoint != null)
        {
            playerTransform.position = fixedStartingPoint.position;
            playerTransform.rotation = fixedStartingPoint.rotation;
        }
        else
        {
            Debug.LogError("Player transform or fixed starting point is not set!");
        }
    }
}
