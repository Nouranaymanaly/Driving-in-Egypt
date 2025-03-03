using UnityEngine;

public class AutoCar : MonoBehaviour
{
    public float speed = 5f;                // Forward speed of the car
    public float turnSpeed = 100f;          // How fast the car turns
    public float directionChangeTime = 8f;  // Time before changing direction (Less frequent)
    public float turnDuration = 0.5f;       // How long the car turns (Shorter turn time)
    public float obstacleDetectionDistance = 5f; // Distance to detect obstacles

    private float changeDirectionTimer;
    private float turningTimer = 0f;
    private int turnDirection = 0; // 0 = no turn, -1 = left, 1 = right

    void Start()
    {
        changeDirectionTimer = directionChangeTime;
    }

    void Update()
    {
        // Move forward automatically
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Reduce direction change timer
        changeDirectionTimer -= Time.deltaTime;

        // If it's time to change direction, start turning
        if (changeDirectionTimer <= 0)
        {
            turnDirection = Random.Range(-1, 2); // Randomly choose left (-1), right (1), or no turn (0)
            turningTimer = turnDuration; // Start the short turn timer
            changeDirectionTimer = directionChangeTime; // Reset the direction change timer
        }

        // Apply turning for a short duration
        if (turningTimer > 0)
        {
            transform.Rotate(Vector3.up, turnDirection * turnSpeed * Time.deltaTime);
            turningTimer -= Time.deltaTime;
        }

// CHECK layers! !
        // Check for obstacles ahead
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, obstacleDetectionDistance))
        {
            if (hit.collider.CompareTag("Obstacle") || hit.collider.CompareTag("Building") || hit.collider.CompareTag("Person") || hit.collider.CompareTag("Car")|| hit.collider.CompareTag("Player")) // Make sure obstacles have the "Obstacle" tag
            {
                // Turn around if hitting an obstacle
                transform.Rotate(Vector3.up, 180);
                changeDirectionTimer = directionChangeTime; // Reset direction change timer
            }
        }
    }
}