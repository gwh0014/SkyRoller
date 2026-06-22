using UnityEngine;

// Hazard: a block that sweeps side to side across the path. The player must
// dodge it; being hit ends the run.
public class MovingObstacleHazard : MonoBehaviour
{
    public float range = 2.5f;
    public float speed = 2f;
    public float phase = 0f;

    Vector3 startLocalPos;

    void Start()
    {
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        Vector3 p = startLocalPos;
        p.x = startLocalPos.x + Mathf.Sin(Time.time * speed + phase) * range;
        transform.localPosition = p;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
