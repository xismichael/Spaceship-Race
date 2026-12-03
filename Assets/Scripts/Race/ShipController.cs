using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the ship forward automatically along +Z. The player steers on X and Y
/// inside fixed limits.
/// </summary>
public class ShipController : MonoBehaviour
{
    [Header("Forward motion")]
    [Tooltip("Forward speed in units per second.")]
    public float forwardSpeed = 40f;

    [Header("Steering")]
    [Tooltip("Maximum sideways and vertical speed in units per second.")]
    public float steerSpeed = 18f;
    [Tooltip("How quickly the ship reaches the steering speed. Higher is sharper.")]
    public float steerResponse = 6f;
    [Tooltip("Half-size of the area the ship can move in (X, Y).")]
    public Vector2 limits = new Vector2(14f, 8f);

    [Header("Visual tilt")]
    [Tooltip("Child transform that tilts with the steering. Optional.")]
    public Transform model;
    public float maxRollDegrees = 35f;
    public float maxPitchDegrees = 20f;

    /// <summary>Current forward speed. Other scripts can read it.</summary>
    public float CurrentSpeed => forwardSpeed;

    InputAction moveAction;
    Vector2 steerVelocity;

    void OnEnable()
    {
        moveAction = InputSystem.actions != null ? InputSystem.actions.FindAction("Player/Move") : null;
        moveAction?.Enable();
    }

    void Update()
    {
        Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        input = Vector2.ClampMagnitude(input, 1f);

        // Smooth the steering so the ship does not snap.
        float blend = 1f - Mathf.Exp(-steerResponse * Time.deltaTime);
        steerVelocity = Vector2.Lerp(steerVelocity, input * steerSpeed, blend);

        Vector3 position = transform.position;
        position.x += steerVelocity.x * Time.deltaTime;
        position.y += steerVelocity.y * Time.deltaTime;
        position.z += forwardSpeed * Time.deltaTime;

        // Stop at the limits and remove the speed into the wall.
        if (Mathf.Abs(position.x) > limits.x)
        {
            position.x = Mathf.Sign(position.x) * limits.x;
            steerVelocity.x = 0f;
        }
        if (Mathf.Abs(position.y) > limits.y)
        {
            position.y = Mathf.Sign(position.y) * limits.y;
            steerVelocity.y = 0f;
        }
        transform.position = position;

        if (model != null && steerSpeed > 0f)
        {
            float roll = -steerVelocity.x / steerSpeed * maxRollDegrees;
            float pitch = -steerVelocity.y / steerSpeed * maxPitchDegrees;
            model.localRotation = Quaternion.Euler(pitch, 0f, roll);
        }
    }
}
