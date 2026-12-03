using UnityEngine;

/// <summary>
/// Follows a target from behind. The camera stays locked on Z and follows
/// X and Y with a small delay, so steering is visible.
/// </summary>
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    [Tooltip("Camera position relative to the target.")]
    public Vector3 offset = new Vector3(0f, 2.4f, -8.5f);
    [Tooltip("How much of the target's X and Y movement the camera follows (0 to 1).")]
    [Range(0f, 1f)] public float lateralFollow = 0.7f;
    [Tooltip("How quickly the camera catches up on X and Y. Higher is tighter.")]
    public float followResponse = 5f;
    [Tooltip("How far ahead of the target the camera looks.")]
    public float lookAhead = 20f;

    Vector2 lateral;

    void Start()
    {
        if (target == null) return;
        lateral = new Vector2(target.position.x, target.position.y) * lateralFollow;
        Apply();
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector2 wanted = new Vector2(target.position.x, target.position.y) * lateralFollow;
        float blend = 1f - Mathf.Exp(-followResponse * Time.deltaTime);
        lateral = Vector2.Lerp(lateral, wanted, blend);
        Apply();
    }

    void Apply()
    {
        transform.position = new Vector3(
            lateral.x + offset.x,
            lateral.y + offset.y,
            target.position.z + offset.z);

        Vector3 lookPoint = new Vector3(lateral.x, lateral.y, target.position.z + lookAhead);
        transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
    }
}
