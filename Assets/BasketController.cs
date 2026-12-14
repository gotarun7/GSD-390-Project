using UnityEngine;

public class BasketController : MonoBehaviour
{
    public float moveSpeed = 12f;

    void Update()
    {
        if (!GameManager.Instance.hasStarted || GameManager.Instance.isGameOver)
        {
            return;
        }

        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);

        Vector3 clampedPos = transform.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, -7.5f, 7.5f);
        transform.position = clampedPos;
    }

    void OnCollisionEnter(Collision collision)
    {
        AppleItem item = collision.gameObject.GetComponent<AppleItem>();

        if (item != null && item.isRotten)
        {
            GameManager.Instance.LoseLife();
        }
        else if (item != null)
        {
            GameManager.Instance.AddScore(item.pointValue);
        }
        else
        {
            GameManager.Instance.AddScore(1);
        }

        Destroy(collision.gameObject);
    }
}