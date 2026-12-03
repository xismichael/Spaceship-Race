using UnityEngine;

/// <summary>
/// Slowly spins the camera in place so the skybox drifts behind the UI.
/// </summary>
public class CameraRotator : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second, per axis.")]
    public Vector3 degreesPerSecond = new Vector3(0f, 3f, 0f);

    void Update()
    {
        transform.Rotate(degreesPerSecond * Time.deltaTime, Space.World);
    }
}
