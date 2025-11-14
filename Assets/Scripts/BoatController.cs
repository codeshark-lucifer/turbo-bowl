using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    public static BoatController Instance;

    [Header("Components")]
    public Rigidbody rb;

    [Header("Movement")]
    public float forwardForce = 1000f;
    public float turnTorque = 500f;
    public float maxSpeed = 20f;
    public float dragOnWater = 0.98f;
    public float angularDragOnWater = 0.95f;

    [Header("Lift & Stability")]
    public float liftForce = 30f;
    public float liftDamping = 2f;
    public float maxLiftAngle = 10f;
    public float maxRollAngle = 45f;
    public float maxPitchAngle = 20f;
    public float uprightStrength = 4f;

    [Header("Sink Settings")]
    public float sinkYLimit = -5f;

    [Header("Input")]
    public Vector2 moveInput;

    private void Awake()
    {
        Instance = this;
        if (rb == null) rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.gameState != GameState.Playing)
            return;
        StabilizeBoat();
        if (!GameManager.Instance.IsStated) return;
        moveInput = InputManager.Instance.MoveInput;

        HandleMovement();
        ApplyLift();
    }

    private void HandleMovement()
    {
        // Forward/back
        if (Mathf.Abs(moveInput.y) > 0.01f)
        {
            rb.AddForce(transform.forward * moveInput.y * forwardForce * Time.fixedDeltaTime, ForceMode.Force);
        }

        // Turn
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            rb.AddTorque(Vector3.up * moveInput.x * turnTorque * Time.fixedDeltaTime, ForceMode.Force);
        }

        // Limit speed
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        // Apply water drag
        rb.linearVelocity *= dragOnWater;
        rb.angularVelocity *= angularDragOnWater;
    }

    private void ApplyLift()
    {
        float speedPercent = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);
        float targetPitch = speedPercent * maxLiftAngle;

        Quaternion targetRotation = Quaternion.Euler(
            -targetPitch,
            transform.eulerAngles.y,
            transform.eulerAngles.z
        );

        rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * liftDamping));

        if (speedPercent > 0.7f)
        {
            rb.AddForce(Vector3.up * liftForce * speedPercent * Time.fixedDeltaTime, ForceMode.Force);
        }
    }

    private void StabilizeBoat()
    {
        // Target upright rotation
        Quaternion target = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        // How far tilted the boat is
        Quaternion delta = target * Quaternion.Inverse(transform.rotation);
        delta.ToAngleAxis(out float angle, out Vector3 axis);

        // Ignore tiny noise
        if (angle > 180f) angle -= 360f;
        if (Mathf.Abs(angle) < 1f) return;

        // Apply stabilization torque
        float torqueForce = uprightStrength * angle * Mathf.Deg2Rad;

        rb.AddTorque(axis * torqueForce, ForceMode.Acceleration);

        // Optional: Damp spinning so it doesn't overshoot
        rb.angularVelocity *= 0.98f;
    }


}
