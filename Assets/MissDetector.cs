using UnityEngine;

public class MissDetector : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        AppleItem item = collision.gameObject.GetComponent<AppleItem>();

        if (item == null || !item.isRotten)
        {
            GameManager.Instance.LoseLife();
        }

        Destroy(collision.gameObject);
    }
}