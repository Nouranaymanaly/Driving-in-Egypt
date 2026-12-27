using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    [Header("People Settings")]
    public GameObject[] peoplePrefabs; // Array of different people prefabs
    public int maxPeople = 10; // Limit people in scene
    public Transform[] peopleSpawnPoints; // Positions where people can spawn
    public float peopleSpawnIntervalMin = 3f;
    public float peopleSpawnIntervalMax = 7f;

    [Header("Car Settings")]
    public GameObject[] carPrefabs; // Array of different car prefabs
    public int maxCars = 12; // Limit cars in scene (includes cars placed in the scene)
    public Transform[] carSpawnPoints; // Positions where cars can spawn
    public float carSpawnIntervalMin = 5f;
    public float carSpawnIntervalMax = 10f;
    public float carSpawnClearRadius = 8f; // Skip a spawn if a vehicle is this close to the spawn point

    private int currentPeopleCount = 0;
    private int currentCarCount = 0;

    void Start()
    {
        // Start spawning people & cars
        StartCoroutine(SpawnPeople());
        StartCoroutine(SpawnCars());
    }

    IEnumerator SpawnPeople()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(peopleSpawnIntervalMin, peopleSpawnIntervalMax));

            if (currentPeopleCount < maxPeople)
            {
                Transform spawnPoint = peopleSpawnPoints[Random.Range(0, peopleSpawnPoints.Length)];
                GameObject person = Instantiate(peoplePrefabs[Random.Range(0, peoplePrefabs.Length)], spawnPoint.position, spawnPoint.rotation);
                person.transform.parent = transform; // Parent to SpawnManager for organization
                person.GetComponent<PeopleController>().enabled = true;
            }
        }
    }

    IEnumerator SpawnCars()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(carSpawnIntervalMin, carSpawnIntervalMax));

            if (currentCarCount < maxCars)
            {
                Transform spawnPoint = carSpawnPoints[Random.Range(0, carSpawnPoints.Length)];
                if (!IsSpawnPointClear(spawnPoint.position)) continue; // Try again after the next interval

                GameObject car = Instantiate(carPrefabs[Random.Range(0, carPrefabs.Length)], spawnPoint.position, spawnPoint.rotation);
                car.transform.parent = transform; // Parent to SpawnManager
            }
        }
    }

    bool IsSpawnPointClear(Vector3 position)
    {
        foreach (Collider nearby in Physics.OverlapSphere(position, carSpawnClearRadius))
        {
            Rigidbody body = nearby.attachedRigidbody;
            if (body != null && (body.CompareTag("Car") || body.CompareTag("Player"))) return false;
        }
        return true;
    }

    // DespawnOffscreen calls these when a car or person appears or is destroyed
    public void OnPersonSpawned() { currentPeopleCount++; }
    public void OnPersonDestroyed() { currentPeopleCount--; }
    public void OnCarSpawned() { currentCarCount++; }
    public void OnCarDestroyed() { currentCarCount--; }
    public static SpawnManager Instance; // Singleton instance

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Set instance
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }
}