using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject goldenApplePrefab;
    public GameObject rottenApplePrefab;
    public float baseSpawnInterval = 1.1f;
    private float timer = 0f;

    void Update()
    {
        if (!GameManager.Instance.hasStarted || GameManager.Instance.isGameOver)
        {
            return;
        }

        timer += Time.deltaTime;
        float currentInterval = baseSpawnInterval / GameManager.Instance.GetDifficultyMultiplier();

        if (timer >= currentInterval)
        {
            timer = 0f;
            SpawnRandomItem();
        }
    }

    void SpawnRandomItem()
    {
        float randomX = Random.Range(-6.5f, 6.5f);
        Vector3 spawnPosition = new Vector3(randomX, 5.5f, 0f);

        int roll = Random.Range(0, 100);
        GameObject prefabToSpawn = applePrefab;

        if (roll < 25 && goldenApplePrefab != null)
        {
            prefabToSpawn = goldenApplePrefab;
        }
        else if (roll < 55 && rottenApplePrefab != null)
        {
            prefabToSpawn = rottenApplePrefab;
        }

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
    }
}