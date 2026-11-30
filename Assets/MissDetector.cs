using System.Diagnostics;
using UnityEngine;

[DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
public class MissDetector : MonoBehaviour
{
    public BasketController basket;

    void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);

        if (basket != null)
        {
            basket.TriggerLose();
        }
    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}