using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Moves the ship forward automatically along +Z while the engine is on.
/// The player steers on X and Y. The ship follows a part of each curve of
/// the course path automatically. The player steers the remaining part.
/// There is no limit of the position. A touch of an obstacle or of a wall
/// box is a hit.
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
    [Tooltip("Speed during a boost, as a multiple of the normal speed.")]
    public float boostSpeedMultiplier = 1.6f;
    [Tooltip("Length of a boost in seconds.")]
    public float boostSeconds = 2f;

    [Header("Steering")]
    [Tooltip("Maximum sideways and vertical speed in units per second.")]
    public float steerSpeed = 18f;
    [Tooltip("How quickly the ship reaches the steering speed. Higher is sharper.")]
    public float steerResponse = 6f;
    [Tooltip("The centre line of the course. Optional: without it, the ship does not follow curves.")]
    public CoursePath path;
    [Tooltip("How much of each curve the ship follows automatically. 0 = the ship flies straight. 1 = the ship stays at the same place in the tunnel.")]
    [Range(0f, 1f)] public float pathFollow = 0.7f;

    [Header("Visual tilt")]
    [Tooltip("Child transform that tilts with the steering. Optional.")]
    public Transform model;
    public float maxRollDegrees = 35f;
    public float maxPitchDegrees = 20f;

    /// <summary>Current forward speed. Other scripts can read it.</summary>
    public float CurrentSpeed { get; private set; }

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
        CurrentSpeed = Mathf.Min(CurrentSpeed, speedAfterHit);
        boostTimer = 0f;
        safeTimer = safeSecondsAfterHit;
        stunTimer = stunSecondsAfterHit;
        HitTaken?.Invoke();
        return true;
    }

    /// <summary>
    /// Starts a boost. The ship sets the strength and the length of the boost,
    /// because they come from its stats.
    /// </summary>
    public void Boost()
    {
        if (!engineOn) return;
        boostMultiplier = boostSpeedMultiplier;
        boostTimer = boostSeconds;
        BoostStarted?.Invoke();
    }

    void OnTriggerEnter(Collider other) => Touch(other);

    // A ship that is still in a cluster when the safe time stops gets a new hit.
    void OnTriggerStay(Collider other) => Touch(other);

    void Touch(Collider other)
    {
        if (safeTimer > 0f) return;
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

        // The ship follows a part of the curve automatically.
        Vector2 center = path != null ? path.CenterAt(position.z) : Vector2.zero;
        Vector2 curve = (center - centerBefore) * pathFollow;
        position.x += curve.x;
        position.y += curve.y;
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
