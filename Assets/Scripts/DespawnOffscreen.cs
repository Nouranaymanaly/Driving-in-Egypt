using UnityEngine;

// Removes cars and people that fall off the map, and keeps SpawnManager's counts
// correct however the object is created or destroyed.
public class DespawnOffscreen : MonoBehaviour
{
    private bool isCounted = false;

    void Start()
    {
        if (SpawnManager.Instance == null) return;

        if (CompareTag("Person")) SpawnManager.Instance.OnPersonSpawned();
        else if (CompareTag("Car")) SpawnManager.Instance.OnCarSpawned();
        isCounted = true;
    }

    void Update()
    {
        if (transform.position.y < -100) Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (!isCounted || SpawnManager.Instance == null) return;

        if (CompareTag("Person")) SpawnManager.Instance.OnPersonDestroyed();
        else if (CompareTag("Car")) SpawnManager.Instance.OnCarDestroyed();
    }
}
