using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float moveSpeed = 10f;

    void Update()
    {
        
        if (!GameManager.Instance.hasStarted || GameManager.Instance.isGameOver)
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);

        
        GameManager.Instance.AddScore();
    }
}