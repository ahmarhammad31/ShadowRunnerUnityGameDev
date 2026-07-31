using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin Prefab")]
    public GameObject coinPrefab;
    
    [Header("Spawn Settings")]
    public float spawnDistance = 50f;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 3f;
    private float nextSpawnTime;
    
    [Header("Lane Settings")]
    public float laneDistance = 3f;
    private int[] lanes = { -1, 0, 1 }; // Left, Middle, Right
    
    [Header("Spawn Height")]
    public float coinHeight = 1f;
    
    [Header("Spawn Chance")]
    [Range(0f, 1f)]
    public float spawnChance = 0.7f; // 70% chance to spawn
    
    void Start()
    {
        nextSpawnTime = Time.time + 2f; // Initial delay
    }
    
    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;
        
        if (Time.time >= nextSpawnTime)
        {
            if (Random.value <= spawnChance)
            {
                SpawnCoin();
            }
            CalculateNextSpawnTime();
        }
    }

    void SpawnCoin()
    {
        if (coinPrefab == null) return;

        int randomLane = lanes[Random.Range(0, lanes.Length)];
        Vector3 spawnPosition = new Vector3(randomLane * laneDistance, coinHeight, spawnDistance);

        // Yahan hum 90 rotation fix kar rahe hain
        Quaternion coinRotation = Quaternion.Euler(90, 0, 0);

        Instantiate(coinPrefab, spawnPosition, coinRotation);
    }

    void CalculateNextSpawnTime()
    {
        float interval = Random.Range(minSpawnInterval, maxSpawnInterval);
        nextSpawnTime = Time.time + interval;
    }
}