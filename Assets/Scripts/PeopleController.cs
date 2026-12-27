using UnityEngine;
using System.Collections;

public class PeopleController : MonoBehaviour
{
    public float minWaitTime = 3f; // Random start delay (min)
    public float maxWaitTime = 7f; // Random start delay (max)
    public float speed = 1f;
    public float deadBodyTime = 5f; // How long a hit person stays before being removed
    public float endPositionX; // Where the person should stop
    public float endPositionZ;
    private Animator animator;
    private bool canMove = false;
    private bool isDead = false;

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

    // Called by the player's car. Returns true only the first time this person is hit.
    public bool Hit()
    {
        if (isDead) return false;

        isDead = true;
        canMove = false;
        StopAllCoroutines(); // Cancel a pending start or despawn

        // Stop the body from blocking or being hit again, without it falling through the ground
        GetComponent<Rigidbody>().isKinematic = true;
        foreach (Collider bodyCollider in GetComponentsInChildren<Collider>()) bodyCollider.enabled = false;

        animator.SetBool("isDead", true);
        Destroy(gameObject, deadBodyTime);
        return true;
    }
}
