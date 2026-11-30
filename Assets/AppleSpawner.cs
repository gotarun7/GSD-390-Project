using System.Diagnostics;
using UnityEngine;

[DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
public class AppleSpawner : MonoBehaviour
{
    // This slot will hold our Apple Prefab
    public GameObject applePrefab;
    public float spawnInterval = 1.5f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Pick a random horizontal spot near the top of the screen
            float randomX = Random.Range(-6f, 6f);
            Vector3 spawnPosition = new Vector3(randomX, 5f, 0f);

            // Create a new copy of the Apple Prefab at that position
            Instantiate(applePrefab, spawnPosition, Quaternion.identity);
        }
    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}