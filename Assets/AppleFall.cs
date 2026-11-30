using UnityEngine;

public class AppleFall : MonoBehaviour
{
    public float extraFallSpeed = 2.5f;

    void Update()
    {
        transform.Translate(Vector3.down * extraFallSpeed * Time.deltaTime);
    }
}