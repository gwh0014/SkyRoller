using UnityEngine;

// Hazard: a conveyor that shoves the player sideways (toward the edge) while
// they are on it, affecting their movement.
public class SidePushZone : MonoBehaviour
{
    public float pushVelocity = 4f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var pm = other.GetComponent<PlayerMovement>();
            if (pm != null) pm.ApplySidePush(pushVelocity, 0.3f);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var pm = other.GetComponent<PlayerMovement>();
            if (pm != null) pm.ApplySidePush(pushVelocity, 0.3f);
        }
    }
}
