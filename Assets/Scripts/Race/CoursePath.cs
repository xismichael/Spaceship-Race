using UnityEngine;

/// <summary>
/// The centre line of the course. The line goes along +Z and moves to the
/// left, to the right, up, and down. The course, the barrier, the ship
/// limits, and the camera all use this line.
/// The line is straight at the two gates. The same seed gives the same line.
/// </summary>
public class CoursePath : MonoBehaviour
{
    [Tooltip("The same seed always gives the same path.")]
    public int seed = 7;
    public Transform startGate;
    public Transform finishGate;

    [Header("Horizontal shift")]
    [Tooltip("Largest move to the left or right: of the long wave, and of the short wave.")]
    public Vector2 horizontalShift = new Vector2(20f, 6f);
    [Tooltip("Length of one full wave: the long wave, and the short wave.")]
    public Vector2 horizontalLength = new Vector2(600f, 260f);

    [Header("Vertical shift")]
    [Tooltip("Largest move up or down: of the long wave, and of the short wave.")]
    public Vector2 verticalShift = new Vector2(10f, 4f);
    [Tooltip("Length of one full wave: the long wave, and the short wave.")]
    public Vector2 verticalLength = new Vector2(450f, 200f);

    [Header("Gates")]
    [Tooltip("The path is straight for this distance after the start gate and before the finish gate.")]
    public float straightAtGates = 50f;
    [Tooltip("The shifts grow to their full size across this distance.")]
    public float blendDistance = 150f;

    float[] phases;

    /// <summary>The centre of the course (X, Y) at a position along Z.</summary>
    public Vector2 CenterAt(float z)
    {
        if (startGate == null || finishGate == null) return Vector2.zero;
        if (phases == null)
        {
            var random = new System.Random(seed);
            phases = new float[4];
            for (int i = 0; i < phases.Length; i++) phases[i] = (float)random.NextDouble() * Mathf.PI * 2f;
        }

        float first = startGate.position.z + straightAtGates;
        float last = finishGate.position.z - straightAtGates;
        float distance = Mathf.Max(blendDistance, 0.01f);
        float size = Mathf.SmoothStep(0f, 1f, (z - first) / distance) * Mathf.SmoothStep(0f, 1f, (last - z) / distance);
        if (size <= 0f) return Vector2.zero;

        float d = z - first;
        float x = Wave(d, horizontalShift.x, horizontalLength.x, phases[0]) + Wave(d, horizontalShift.y, horizontalLength.y, phases[1]);
        float y = Wave(d, verticalShift.x, verticalLength.x, phases[2]) + Wave(d, verticalShift.y, verticalLength.y, phases[3]);
        return new Vector2(x, y) * size;
    }

    static float Wave(float distance, float shift, float length, float phase) =>
        length > 0f ? shift * Mathf.Sin(distance / length * Mathf.PI * 2f + phase) : 0f;
}
