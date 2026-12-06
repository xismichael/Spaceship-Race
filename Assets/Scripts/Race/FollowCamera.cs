using UnityEngine;

/// <summary>
/// Follows a target from behind. The camera stays locked on Z and follows
/// X and Y with a small delay, so steering is visible. With a course path,
/// the camera stays on the path and looks along it.
/// </summary>
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    [Tooltip("The centre line of the course. Optional.")]
    public CoursePath path;
    [Tooltip("Camera position relative to the target.")]
    public Vector3 offset = new Vector3(0f, 2.4f, -8.5f);
    [Tooltip("How much of the target's X and Y movement the camera follows (0 to 1).")]
    [Range(0f, 1f)] public float lateralFollow = 0.7f;
    [Tooltip("Largest distance (X, Y) that the camera stays behind the ship, when the ship is far from the path.")]
    public Vector2 maxLag = new Vector2(4.2f, 2.4f);
    [Tooltip("How quickly the camera catches up on X and Y. Higher is tighter.")]
    public float followResponse = 5f;
    [Tooltip("How far ahead of the target the camera looks.")]
    public float lookAhead = 20f;
    [Tooltip("Extra field of view in degrees when the ship is at 2 times its normal speed. This shows a boost.")]
    public float boostFieldOfView = 22f;
    [Tooltip("Field of view that the camera loses when the ship is stopped. This shows a slow ship.")]
    public float slowFieldOfView = 12f;
    [Tooltip("How far the camera shakes when the ship hits an obstacle.")]
    public float hitShake = 0.7f;
    [Tooltip("Length of the shake in seconds.")]
    public float hitShakeSeconds = 0.45f;

    Vector2 lateral;
    Camera followCamera;
    ShipController ship;
    float baseFieldOfView;
    float shakeTimer;

    void Start()
    {
        if (target == null) return;
        followCamera = GetComponent<Camera>();
        ship = target.GetComponent<ShipController>();
        if (followCamera != null) baseFieldOfView = followCamera.fieldOfView;
        if (ship != null) ship.HitTaken += StartShake;
        lateral = Wanted();
        Apply();
    }

    /// <summary>The centre of the course at a position along Z.</summary>
    Vector2 CenterAt(float z) => path != null ? path.CenterAt(z) : Vector2.zero;

    /// <summary>The camera follows all of the path, and a part of the steering.</summary>
    Vector2 Wanted()
    {
        Vector2 center = CenterAt(target.position.z);
        Vector2 position = new Vector2(target.position.x, target.position.y);
        // The course has no limit, so the camera never stays far behind the ship.
        Vector2 lag = (position - center) * (1f - lateralFollow);
        lag.x = Mathf.Clamp(lag.x, -maxLag.x, maxLag.x);
        lag.y = Mathf.Clamp(lag.y, -maxLag.y, maxLag.y);
        return position - lag;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector2 wanted = Wanted();
        float blend = 1f - Mathf.Exp(-followResponse * Time.deltaTime);
        lateral = Vector2.Lerp(lateral, wanted, blend);
        Apply();

        if (followCamera != null && ship != null && ship.forwardSpeed > 0f)
        {
            float extraSpeed = ship.CurrentSpeed / ship.forwardSpeed - 1f;
            float wantedFieldOfView = baseFieldOfView + extraSpeed * (extraSpeed > 0f ? boostFieldOfView : slowFieldOfView);
            followCamera.fieldOfView = Mathf.Lerp(followCamera.fieldOfView, wantedFieldOfView, blend);
        }
    }

    void OnDestroy()
    {
        if (ship != null) ship.HitTaken -= StartShake;
    }

    void StartShake()
    {
        shakeTimer = hitShakeSeconds;
    }

    void Apply()
    {
        transform.position = new Vector3(
            lateral.x + offset.x,
            lateral.y + offset.y,
            target.position.z + offset.z);

        // A short shake that gets weaker, after an obstacle hit.
        if (shakeTimer > 0f && hitShakeSeconds > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float strength = hitShake * Mathf.Clamp01(shakeTimer / hitShakeSeconds);
            transform.position += (Vector3)(Random.insideUnitCircle * strength);
        }

        // Look at the place where the path goes, so the camera turns into each curve.
        Vector2 turn = CenterAt(target.position.z + lookAhead) - CenterAt(target.position.z);
        Vector3 lookPoint = new Vector3(lateral.x + turn.x, lateral.y + turn.y, target.position.z + lookAhead);
        transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
    }
}
