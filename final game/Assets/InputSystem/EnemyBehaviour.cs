using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public float maxHealth = 50f; // Maximum health of the enemy
    private float currentHealth; // Current health of the enemy
    public float respawnDelay = 5f; // Delay before enemy respawns
    private Vector3 spawnPosition; // Initial spawn position of the enemy
    public Canvas scoreCanvas; // Reference to the Canvas containing the score
    private static int score = 0; // Current score (static)

    void Start()
    {
        currentHealth = maxHealth; // Initialize current health to max health
        spawnPosition = transform.position; // Record initial spawn position
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check if the collision is with a GameObject tagged as "Projectile"
        if (collision.gameObject.CompareTag("Projectile"))
        {
            // Reduce the enemy's health by 10 (change this value according to your requirement)
            currentHealth -= 15f;

            // Check if the enemy's health is less than or equal to 0
            if (currentHealth <= 0)
            {
                // Destroy the enemy GameObject
                DestroyEnemy();

                // Increment the score (static)
                score++;
                UpdateScore();
            }
        }
    }

    // Method to respawn the enemy after a delay
    void RespawnEnemy()
    {
        // Reset health to max health
        currentHealth = maxHealth;

        // Reset position to initial spawn position
        transform.position = spawnPosition;

        // Reactivate the GameObject (in case it was deactivated before)
        gameObject.SetActive(true);
    }

    // Method to handle enemy destruction
    void DestroyEnemy()
    {
        // Deactivate the GameObject (hide it)
        gameObject.SetActive(false);

        // Invoke respawn after the specified delay
        Invoke("RespawnEnemy", respawnDelay);
    }

    // Method to update the score on the canvas
    static void UpdateScore() // Changed to static
    {
        // Find all EnemyBehaviour instances in the scene and update the score for each
        EnemyBehaviour[] enemies = FindObjectsOfType<EnemyBehaviour>();
        foreach (EnemyBehaviour enemy in enemies)
        {
            // Get the Text component from the Canvas of each enemy
            TMPro.TextMeshProUGUI scoreText = enemy.scoreCanvas.GetComponentInChildren<TMPro.TextMeshProUGUI>();

            // Update the score text
            scoreText.text = "Score: " + score;
        }
    }

    void Update()
    {
        // Check if the player pressed the "E" key to reset the score
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Reset the score to zero
            score = 0;

            // Update the score on the canvas
            UpdateScore();
        }
    }
}
