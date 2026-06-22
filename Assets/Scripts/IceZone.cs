using UnityEngine;

// Hazard: while on the ice the player's steering becomes sluggish/slippery,
// affecting their control.
public class IceZone : MonoBehaviour
{
    public float slipDuration = 2.5f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var pm = other.GetComponent<PlayerMovement>();
            if (pm != null) pm.ApplySlip(slipDuration);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var pm = other.GetComponent<PlayerMovement>();
            if (pm != null) pm.ApplySlip(0.3f);
        }
    }
}
