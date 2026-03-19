using UnityEngine;

public class Spawner : MonoBehaviour
{
    /*
     * Spawner controls the spawning of blocks.
     * It starts with a certain spawn rate and gradually increases the spawn frequency over time,
     * making the game more difficult as it progresses.
     * */
    public GameObject blockPrefab;

    [Header("Spawn Position")]
    public float spawnXRange = 8f;
    public float spawnY = 6f;

    [Header("Spawn Rate")]
    public float startSpawnRate = 0.5f;   // initial interval
    public float minSpawnRate = 0.1f;     // fastest interval
    public float spawnAcceleration = 0.0005f; // how fast spawn interval decreases per second

    [Header("Block Size/Rotation")]
    public float minRotation = -15f;
    public float maxRotation = 15f;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;

    private float currentSpawnRate;

    void Start()
    {
        currentSpawnRate = startSpawnRate;
        Invoke("SpawnBlock", currentSpawnRate);
    }

    void SpawnBlock()
    {
        // Random horizontal position
        float x = Random.Range(-spawnXRange, spawnXRange);
        Vector2 spawnPos = new Vector2(x, spawnY);

        // Spawn block with random rotation
        GameObject block = Instantiate(blockPrefab, spawnPos, Quaternion.Euler(0, 0, Random.Range(minRotation, maxRotation)));

        // Random scale
        float scale = Random.Range(minScale, maxScale);
        block.transform.localScale = new Vector3(scale, scale, 1);

        // Gradually decrease spawn interval (faster spawns)
        currentSpawnRate -= spawnAcceleration;
        if (currentSpawnRate < minSpawnRate)
            currentSpawnRate = minSpawnRate;

        // Schedule next spawn
        Invoke("SpawnBlock", currentSpawnRate);
    }
}