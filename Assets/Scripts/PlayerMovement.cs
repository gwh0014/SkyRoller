using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 4f;
    public float horizontalSpeed = 6f;

    Rigidbody rb;

    Vector2 moveInput;

    float deltaXSmooth;
    float deltaXVel;

    float originalForwardSpeed;

    bool controlEnabled = true;

    // Slip (ice) state.
    float slipTimer;
    const float normalSmoothTime = 0.1f;
    const float slipSmoothTime = 0.6f;

    // Side-push (conveyor) state.
    float sidePushVelocity;
    float sidePushTimer;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalForwardSpeed = forwardSpeed;
    }
    
    public void ActivateSpeedBoost(float boostSpeed, float duration)
    {
        StartCoroutine(SpeedBoostRoutine(boostSpeed, duration));
    }

    private IEnumerator SpeedBoostRoutine(float boostSpeed, float duration)
    {
        forwardSpeed = boostSpeed;
        yield return new WaitForSeconds(duration);
        forwardSpeed = originalForwardSpeed;
    }

    // Called by IceZone hazards: makes steering sluggish/slippery for a while.
    public void ApplySlip(float duration)
    {
        slipTimer = Mathf.Max(slipTimer, duration);
    }

    // Called by SidePushZone (conveyor) hazards: shoves the player sideways.
    public void ApplySidePush(float velocity, float duration)
    {
        sidePushVelocity = velocity;
        sidePushTimer = Mathf.Max(sidePushTimer, duration);
    }

    // Called by GameManager on death: freezes the player.
    public void StopMovement()
    {
        controlEnabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        if (!controlEnabled)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        float smoothTime = normalSmoothTime;
        if (slipTimer > 0f)
        {
            slipTimer -= Time.fixedDeltaTime;
            smoothTime = slipSmoothTime;
        }

        deltaXSmooth = Mathf.SmoothDamp(
            deltaXSmooth,
            moveInput.x,
            ref deltaXVel,
            smoothTime
            );

        float x = deltaXSmooth * horizontalSpeed;

        if (sidePushTimer > 0f)
        {
            sidePushTimer -= Time.fixedDeltaTime;
            x += sidePushVelocity;
        }

        Vector3 movement = new Vector3(
            x,
            rb.linearVelocity.y,
            forwardSpeed
        );
        rb.linearVelocity = movement;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
