using UnityEngine;

public class MissDetector : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);

        
        GameManager.Instance.TriggerLose();
    }
}