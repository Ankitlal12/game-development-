using UnityEngine;

public class ProjectileLauncher : MonoBehaviour
{
    [SerializeField] private Rigidbody projectileRigidBody;
    [SerializeField] private float projectilePower = 1500;
    [SerializeField] private GameObject muzzle;
    [SerializeField] private float COOLDOWN_TIME = 0.5f;
    [SerializeField] private AudioSource bulletSound; // Add AudioSource for bullet sound
    private float coolDown = 0;

    // Update is called once per frame
    void Update()
    {
        if (coolDown <= 0)
        {
            if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.Mouse1))
            {
                coolDown = COOLDOWN_TIME;
                // Instantiate the projectile.
                Rigidbody aInstance = Instantiate(projectileRigidBody,
                muzzle.transform.position, transform.rotation) as Rigidbody;
                // Add force.
                Vector3 forward = transform.TransformDirection(Vector3.forward);
                aInstance.AddForce(forward * projectilePower);
                // Play bullet sound
                bulletSound.Play();
                // Destroy the object after X seconds.
                Destroy(aInstance.gameObject, 0.5f);
            }
        }
        else
        {
            coolDown -= Time.deltaTime;
        }
    }

    // Called when the bullet collides with something
    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision is with an enemy or a wall
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Wall"))
        {
            // Get the rigidbody of the bullet
            Rigidbody bulletRigidbody = GetComponent<Rigidbody>();

            // Set the bullet's velocity to zero upon collision
            bulletRigidbody.velocity = Vector3.zero;

            // Optionally, you can also disable the collider of the bullet to prevent further interactions
            GetComponent<Collider>().enabled = false;
        }
    }
}
