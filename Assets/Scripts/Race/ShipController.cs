using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the ship forward automatically along +Z while the engine is on.
/// The player steers on X and Y inside limits around the course path.
/// The ship follows a part of each curve of the path automatically. The
/// player steers the remaining part to stay away from the barrier.
/// </summary>
public class ShipController : MonoBehaviour
{
    [Header("Forward motion")]
    [Tooltip("Forward speed in units per second when the engine is on.")]
    public float forwardSpeed = 40f;
    [Tooltip("How quickly the ship reaches the forward speed, in units per second squared.")]
    public float acceleration = 15f;
    [Tooltip("How quickly the ship stops when the engine is off, in units per second squared.")]
    public float braking = 25f;
    [Tooltip("When off, the ship slows to a stop and does not steer.")]
    public bool engineOn = true;

    [Header("Hits and boosts")]
    [Tooltip("After a hit, the ship cannot take a second hit for this many seconds.")]
    public float safeSecondsAfterHit = 1.5f;
    [Tooltip("After a hit, the ship stays slow for this many seconds before it accelerates again.")]
    public float stunSecondsAfterHit = 0.5f;
    [Tooltip("How quickly the ship reaches the boost speed, in units per second squared.")]
    public float boostAcceleration = 60f;
    [Tooltip("Multiplies the speed that an obstacle leaves the ship with. A heavy ship has a larger value.")]
    public float hitSpeedScale = 1f;

    [Header("Steering")]
    [Tooltip("Maximum sideways and vertical speed in units per second.")]
    public float steerSpeed = 18f;
    [Tooltip("How quickly the ship reaches the steering speed. Higher is sharper.")]
    public float steerResponse = 6f;
    [Tooltip("Half-size of the area the ship can move in (X, Y), around the course path.")]
    public Vector2 limits = new Vector2(14f, 8f);
    [Tooltip("The centre line of the course. Optional: without it, the limits are around X = 0, Y = 0.")]
    public CoursePath path;
    [Tooltip("How much of each curve the ship follows automatically. 0 = the ship flies straight. 1 = the ship stays at the same place in the tunnel.")]
    [Range(0f, 1f)] public float pathFollow = 0.7f;
    [Tooltip("While the ship touches the barrier, its normal speed is multiplied by this value.")]
    [Range(0.1f, 1f)] public float barrierSpeedScale = 0.75f;

    [Header("Visual tilt")]
    [Tooltip("Child transform that tilts with the steering. Optional.")]
    public Transform model;
    public float maxRollDegrees = 35f;
    public float maxPitchDegrees = 20f;

    /// <summary>Current forward speed. Other scripts can read it.</summary>
    public float CurrentSpeed { get; private set; }

    /// <summary>True while the ship pushes against the barrier.</summary>
    public bool TouchingBarrier { get; private set; }

    /// <summary>True while a boost is active.</summary>
    public bool Boosting => boostTimer > 0f;

    /// <summary>Raised each time an obstacle hit decreases the speed.</summary>
    public event System.Action HitTaken;
    /// <summary>Raised each time a boost starts.</summary>
    public event System.Action BoostStarted;

    InputAction moveAction;
    Vector2 steerVelocity;
    float boostMultiplier = 1f;
    float boostTimer;
    float safeTimer;
    float stunTimer;
    Renderer[] modelRenderers;

    void OnEnable()
    {
        moveAction = InputSystem.actions != null ? InputSystem.actions.FindAction("Player/Move") : null;
        moveAction?.Enable();
    }

    void Start()
    {
        if (model != null) modelRenderers = model.GetComponentsInChildren<Renderer>();
    }

    /// <summary>
    /// Sets the speed to a fixed value after a hit and stops an active boost.
    /// Returns false if the ship is still safe from the last hit.
    /// </summary>
    public bool Hit(float speedAfterHit)
    {
        if (safeTimer > 0f || !engineOn) return false;
        CurrentSpeed = Mathf.Min(CurrentSpeed, speedAfterHit * hitSpeedScale);
        boostTimer = 0f;
        safeTimer = safeSecondsAfterHit;
        stunTimer = stunSecondsAfterHit;
        HitTaken?.Invoke();
        return true;
    }

    /// <summary>Increases the speed to a multiple of the normal speed for a number of seconds.</summary>
    public void Boost(float speedMultiplier, float seconds)
    {
        if (!engineOn) return;
        boostMultiplier = speedMultiplier;
        boostTimer = seconds;
        BoostStarted?.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        Obstacle obstacle = other.GetComponentInParent<Obstacle>();
        if (obstacle != null) Hit(obstacle.speedAfterHit);
    }

    void Update()
    {
        if (boostTimer > 0f) boostTimer -= Time.deltaTime;
        if (safeTimer > 0f) safeTimer -= Time.deltaTime;
        if (stunTimer > 0f) stunTimer -= Time.deltaTime;
        ShowBlink();

        float targetSpeed = !engineOn ? 0f : Boosting ? forwardSpeed * boostMultiplier : forwardSpeed;
        if (TouchingBarrier) targetSpeed *= barrierSpeedScale;
        float rate = targetSpeed < CurrentSpeed ? braking : Boosting ? boostAcceleration : acceleration;
        if (stunTimer > 0f && targetSpeed > CurrentSpeed) rate = 0f;
        CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, rate * Time.deltaTime);

        Vector2 input = engineOn && moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        input = Vector2.ClampMagnitude(input, 1f);

        // Smooth the steering so the ship does not snap.
        float blend = 1f - Mathf.Exp(-steerResponse * Time.deltaTime);
        steerVelocity = Vector2.Lerp(steerVelocity, input * steerSpeed, blend);

        Vector3 position = transform.position;
        Vector2 centerBefore = path != null ? path.CenterAt(position.z) : Vector2.zero;
        position.x += steerVelocity.x * Time.deltaTime;
        position.y += steerVelocity.y * Time.deltaTime;
        position.z += CurrentSpeed * Time.deltaTime;

        // Stop at the barrier and remove the speed into it. The barrier moves with the path.
        Vector2 center = path != null ? path.CenterAt(position.z) : Vector2.zero;

        // The ship follows a part of the curve automatically.
        Vector2 curve = (center - centerBefore) * pathFollow;
        position.x += curve.x;
        position.y += curve.y;

        Vector2 fromCenter = new Vector2(position.x, position.y) - center;
        TouchingBarrier = false;
        if (Mathf.Abs(fromCenter.x) > limits.x)
        {
            fromCenter.x = Mathf.Sign(fromCenter.x) * limits.x;
            steerVelocity.x = 0f;
            TouchingBarrier = true;
        }
        if (Mathf.Abs(fromCenter.y) > limits.y)
        {
            fromCenter.y = Mathf.Sign(fromCenter.y) * limits.y;
            steerVelocity.y = 0f;
            TouchingBarrier = true;
        }
        position.x = center.x + fromCenter.x;
        position.y = center.y + fromCenter.y;
        transform.position = position;

        if (model != null && steerSpeed > 0f)
        {
            float roll = -steerVelocity.x / steerSpeed * maxRollDegrees;
            float pitch = -steerVelocity.y / steerSpeed * maxPitchDegrees;
            model.localRotation = Quaternion.Euler(pitch, 0f, roll);
        }
    }

    /// <summary>The ship blinks while it is safe after a hit.</summary>
    void ShowBlink()
    {
        if (modelRenderers == null) return;
        bool visible = safeTimer <= 0f || Mathf.FloorToInt(safeTimer * 12f) % 2 == 0;
        if (modelRenderers.Length > 0 && modelRenderers[0].enabled == visible) return;
        foreach (Renderer modelRenderer in modelRenderers) modelRenderer.enabled = visible;
    }
}
