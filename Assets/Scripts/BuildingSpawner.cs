using UnityEngine;

public class BuildingSpawner : MonoBehaviour
{
    [Header("Building Prefabs")]
    public GameObject[] buildingPrefabs;

    [Header("Spawn Settings")]
    public float spawnDistance = 100f; // Player se kitni dur spawn ho
    public float sideOffset = 12f;    // Road se kitni dur ho
    public float zOverlap = 0.1f;     // Halki si overlapping taake gap nazar na aaye

    [Header("Player Reference")]
    public Transform player;

    private float nextLeftSpawnZ = 0f;
    private float nextRightSpawnZ = 0f;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;

        // Game start hote hi kuch buildings pehle se bana dena
        for (int i = 0; i < 10; i++)
        {
            SpawnBuilding(true);
            SpawnBuilding(false);
        }
    }

    void Update()
    {
        if (player == null) return;

        // Player move kar raha hai toh mazeed buildings banate jao
        if (nextLeftSpawnZ < player.position.z + spawnDistance)
            SpawnBuilding(true);

        if (nextRightSpawnZ < player.position.z + spawnDistance)
            SpawnBuilding(false);
    }

    void SpawnBuilding(bool isLeftSide)
    {
        int randomIndex = Random.Range(0, buildingPrefabs.Length);
        GameObject prefab = buildingPrefabs[randomIndex];

        // 1. Pehle building instantiate karein (Temporary position par)
        GameObject building = Instantiate(prefab);

        // 2. Building ka size aur pivot check karein
        Renderer rend = building.GetComponentInChildren<Renderer>();
        float buildingLength = 10f; // Default
        Vector3 centerOffset = Vector3.zero;

        if (rend != null)
        {
            buildingLength = rend.bounds.size.z;
            // Agar pivot center mein hai, toh humein offset chahiye hoga
            centerOffset = building.transform.position - rend.bounds.center;
        }

        // 3. Sahi Position Calculate karein
        float currentZ = isLeftSide ? nextLeftSpawnZ : nextRightSpawnZ;
        float xPos = isLeftSide ? -sideOffset : sideOffset;

        // Position formula: Current Z + aadhi lambai (kyunke Unity center se place karta hai)
        Vector3 spawnPos = new Vector3(xPos, 0, currentZ + (buildingLength / 2f));
        building.transform.position = spawnPos;

        // 4. Agla Spawn Point update karein
        if (isLeftSide)
            nextLeftSpawnZ += (buildingLength - zOverlap);
        else
            nextRightSpawnZ += (buildingLength - zOverlap);

        // 5. Mover script lagana
        if (!building.GetComponent<BuildingMover>())
        {
            BuildingMover mover = building.AddComponent<BuildingMover>();
            mover.destroyDistance = -50f; // Player ke piche jahan delete karni hain
        }
    }
}