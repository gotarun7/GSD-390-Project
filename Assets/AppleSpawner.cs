using UnityEngine;

public class AppleSpawner : MonoBehaviour
{
    public GameObject applePrefab;
    public float spawnInterval = 1.5f;
    private float timer = 0f;

    void Update()
    {
        
        if (!GameManager.Instance.hasStarted || GameManager.Instance.isGameOver)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            float randomX = Random.Range(-6f, 6f);
            Vector3 spawnPosition = new Vector3(randomX, 5f, 0f);
            Instantiate(applePrefab, spawnPosition, Quaternion.identity);
        }
    }
}