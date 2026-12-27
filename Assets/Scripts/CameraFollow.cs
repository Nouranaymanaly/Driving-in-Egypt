using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Required for scene reloading

public class CameraFollow : MonoBehaviour
{
    public float maxSpeed = 10f;
    public float acceleration = 3f;
    public float deceleration = 2f;
    public float brakeForce = 20f;
    public float strafeSpeed = 5f;
    public float rotationSpeed = 100f;

    private float currentSpeed = 0f;
    private float rotationY = 0f;

    private float minX = -203f, maxX = 114f;
    private float minZ = -77f, maxZ = 95f;

    public GameObject smokeEffectPrefab;
    public GameObject glassEffectPrefab;
    public AudioClip glassBreakSound;
    private AudioSource audioSource;

    public int lives = 10; // Player starts with 10 lives
    public TextMeshProUGUI livesText; // UI text reference

    public GameObject gameOverPanel; // Reference to Game Over screen UI

    private bool isGameOver = false; // Flag to stop movement on game over

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateLivesUI();
        gameOverPanel.SetActive(false); // Hide Game Over screen at start
    }

// USE ADD FORCE INSTEAD 
    void Update()
    {
        if (isGameOver) return; // Stop movement if game over

        Vector3 moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.UpArrow)) currentSpeed += acceleration * Time.deltaTime;
        else if (Input.GetKey(KeyCode.DownArrow)) currentSpeed -= acceleration * Time.deltaTime;
        else currentSpeed -= deceleration * Time.deltaTime * Mathf.Sign(currentSpeed);

        if (Input.GetKeyDown(KeyCode.Space)) currentSpeed = 0f;
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

        moveDirection += transform.forward * currentSpeed * Time.deltaTime;
        // if (Input.GetKey(KeyCode.LeftArrow)) moveDirection += -transform.right * strafeSpeed * Time.deltaTime;
        // if (Input.GetKey(KeyCode.RightArrow)) moveDirection += transform.right * strafeSpeed * Time.deltaTime;

        Vector3 newPosition = transform.position + moveDirection;
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);
        transform.position = newPosition;

        if (Input.GetKey(KeyCode.LeftArrow)) rotationY -= rotationSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow)) rotationY += rotationSpeed * Time.deltaTime;
        if (Input.GetMouseButton(1)) rotationY += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;

        transform.rotation = Quaternion.Euler(0, rotationY, 0);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isGameOver) return; // No more damage after game over

        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Building"))
        {
            crash(3f, smokeEffectPrefab);
        }
        else if (collision.gameObject.CompareTag("Car"))
        {
            crash(5f, glassEffectPrefab);
            if (glassBreakSound != null && audioSource != null) audioSource.PlayOneShot(glassBreakSound);
            DecreaseLife();
        }
        else if (collision.gameObject.CompareTag("Person"))
        {
            PeopleController person = collision.gameObject.GetComponent<PeopleController>();
            if (person != null && person.Hit()) DecreaseLife(); // Each person costs one life at most
        }
    }

    void crash(float pointsZ, GameObject particlePrefab)
    {
        Vector3 particlePosition = transform.position + transform.forward * pointsZ;
        GameObject particles = Instantiate(particlePrefab, particlePosition, Quaternion.identity);
        Destroy(particles, 2f);
    }

    void DecreaseLife()
    {
        lives--; // Lose a life
        UpdateLivesUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f; // Freeze traffic and people
        gameOverPanel.SetActive(true); // Show Game Over UI
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Time scale survives a scene reload, so reset it
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload scene
    }
}