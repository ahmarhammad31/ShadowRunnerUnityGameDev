using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public float spawnDistance = 60f;
    public float minSpawnInterval = 1.2f;
    public float maxSpawnInterval = 2.5f;
    private float nextSpawnTime;

    [Header("Obstacle Prefabs")]
    public GameObject[] basicObstacles;

    [Header("Lane Settings")]
    public float laneDistance = 3f;
    private int[] lanes = { -1, 0, 1 };

    void Start()
    {
        nextSpawnTime = Time.time + 2f;
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        if (Time.time >= nextSpawnTime)
        {
            SpawnSingleObstacle(); // Abhi simple rakhte hain taake pehle collision set ho
            CalculateNextSpawnTime();
        }
    }

    void SpawnSingleObstacle()
    {
        if (basicObstacles.Length == 0) return;

        int randomLane = lanes[Random.Range(0, lanes.Length)];
        GameObject prefab = basicObstacles[Random.Range(0, basicObstacles.Length)];

        Vector3 spawnPos = new Vector3(randomLane * laneDistance, 0, spawnDistance);
        GameObject obstacle = Instantiate(prefab, spawnPos, Quaternion.identity);

        // 1. JADU: Ye function saare child objects ko "Obstacle" tag de dega
        SetTagRecursively(obstacle, "Obstacle");

        // 2. MOVEMENT: Ensure movement script is attached
        if (!obstacle.GetComponent<ObstacleMover>())
            obstacle.AddComponent<ObstacleMover>();
    }

    // Ye function har child object ko dhoond kar tag lagata hai
    void SetTagRecursively(GameObject obj, string tag)
    {
        obj.tag = tag;
        foreach (Transform child in obj.transform)
        {
            SetTagRecursively(child.gameObject, tag);
        }
    }

    void CalculateNextSpawnTime()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}