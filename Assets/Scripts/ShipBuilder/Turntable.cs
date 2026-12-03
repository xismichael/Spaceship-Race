using UnityEngine;

/// <summary>
/// Turns an object slowly around its own vertical axis, to show a model.
/// </summary>
public class Turntable : MonoBehaviour
{
    public float degreesPerSecond = 30f;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}
