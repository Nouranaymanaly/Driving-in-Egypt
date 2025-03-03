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
    public int maxCars = 5; // Limit cars in scene
    public Transform[] carSpawnPoints; // Positions where cars can spawn
    public float carSpawnIntervalMin = 5f;
    public float carSpawnIntervalMax = 10f;

    private int currentPeopleCount = 0;
    private int currentCarCount = 5;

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
                currentPeopleCount++;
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
                GameObject car = Instantiate(carPrefabs[Random.Range(0, carPrefabs.Length)], spawnPoint.position, spawnPoint.rotation);
                car.transform.parent = transform; // Parent to SpawnManager
                currentCarCount++;
            }
        }
    }

    // Call this function when a car or person is destroyed
    public void OnPersonDestroyed() { currentPeopleCount--; }
    public void OnCarDestroyed() 
    { 
        currentCarCount--; 
        Debug.Log("count cars: " + currentCarCount);
    }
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