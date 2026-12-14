using UnityEngine;

public class AppleFall : MonoBehaviour
{
    public float minFallSpeed = 1.5f;
    public float maxFallSpeed = 5.5f;
    private float chosenSpeed;

    void Start()
    {
        chosenSpeed = Random.Range(minFallSpeed, maxFallSpeed);
    }

    void Update()
    {
        float speed = chosenSpeed * GameManager.Instance.GetDifficultyMultiplier();
        transform.Translate(Vector3.down * speed * Time.deltaTime);
    }
}