using UnityEngine;
public class DespawnOffscreen : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -100)
        {
            checkType();
            Destroy(gameObject);

        }
    }
    // void OnBecameInvisible()
    // {
    //     checkType();
    //     Destroy(gameObject);
    // }
    void checkType()
    {
        if (SpawnManager.Instance != null) // Use the Singleton reference
        {
            if (gameObject.CompareTag("Person"))
            {
                SpawnManager.Instance.OnPersonDestroyed();
            }
            else if (gameObject.CompareTag("Car"))
            {
                SpawnManager.Instance.OnCarDestroyed();
            }
        }

    }
}