using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    public float maxHealth = 200f; // Maximum health of the enemy
    private float currentHealth; // Current health of the enemy
    public float respawnDelay = 15f; // Delay before enemy respawns
    private Vector3 spawnPosition; // Initial spawn position of the enemy
    public Canvas scoreCanvas; // Reference to the Canvas containing the score
    private static int score = 0; // Current score (static)

    public AudioClip deathSound; // Sound to play when the boss dies
    private AudioSource audioSource; // Reference to the AudioSource component

    void Start()
    {
        currentHealth = maxHealth; // Initialize current health to max health
        spawnPosition = transform.position; // Record initial spawn position

        // Get the AudioSource component attached to the boss enemy
        audioSource = GetComponent<AudioSource>();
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
        // Play death sound
        if (deathSound != null && audioSource != null)
        {
            audioSource.clip = deathSound; // Set the audio clip
            audioSource.Play(); // Play the full sound
        }

        // Increment the score (static)
        score++;
        UpdateScore();

        // Deactivate the GameObject (hide it)
        gameObject.SetActive(false);

        // Invoke respawn after the specified delay
        Invoke("RespawnEnemy", respawnDelay);
    }

    // Method to update the score on the canvas
    static void UpdateScore() // Changed to static
    {
        // Find all BossEnemy instances in the scene and update the score for each
        BossEnemy[] bosses = FindObjectsOfType<BossEnemy>();
        foreach (BossEnemy boss in bosses)
        {
            // Get the Text component from the Canvas of each boss
            TMPro.TextMeshProUGUI scoreText = boss.scoreCanvas.GetComponentInChildren<TMPro.TextMeshProUGUI>();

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
