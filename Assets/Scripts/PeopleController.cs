using UnityEngine;
using System.Collections;

public class PeopleController : MonoBehaviour
{
    public float minWaitTime = 3f; // Random start delay (min)
    public float maxWaitTime = 7f; // Random start delay (max)
    public float speed = 1f;
    public float endPositionX; // Where the person should stop
    public float endPositionZ;
    private Animator animator;
    private bool canMove = false;

    void Start()
    {
        endPositionX = transform.position.x + 12f;
        endPositionZ = transform.position.z + 12f;
        animator = GetComponent<Animator>();
        float randomDelay = Random.Range(minWaitTime, maxWaitTime); // Random delay for realism
        StartCoroutine(StartMovingAfterDelay(randomDelay));
    }

    IEnumerator StartMovingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canMove = true; // Start moving after delay
    }

    void Update()
    {
        if (canMove)
        {
            // Move forward
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            animator.SetBool("isMoving", true);

            // Stop when reaching the end position
            if (transform.position.x >= endPositionX || transform.position.z >= endPositionZ)
            {
                animator.SetBool("isMoving", false);
                canMove = false; // Stop movement

                // destroy or reset the NPC
                StartCoroutine(ResetOrDestroy());
            }
        }
    }

    IEnumerator ResetOrDestroy()
    {
        yield return new WaitForSeconds(2f); // Wait before removing or resetting
        Destroy(gameObject); // Destroy after finishing path
    }

    // **🚶 Handle Collision with Player**
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            canMove = false; // Stop movement
            animator.SetBool("isMoving", false);
            animator.SetBool("isDead", true); // Set isDead animation to true

            // Reset isDead animation after 2 seconds
            StartCoroutine(ResetIsDead());
        }
    }

    IEnumerator ResetIsDead()
    {
        yield return new WaitForSeconds(5f);
        animator.SetBool("isDead", false); // Reset the animation
    }
}