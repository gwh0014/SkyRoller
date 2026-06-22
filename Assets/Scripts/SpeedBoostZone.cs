using UnityEngine;

public class SpeedBoostZone : MonoBehaviour
{
    public float boostSpeed = 10f;
    public float boostDuration = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.ActivateSpeedBoost(boostSpeed, boostDuration);
            }
        }
    }
}
