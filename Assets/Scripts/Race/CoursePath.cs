using UnityEngine;

/// <summary>
/// The centre line of the course. The line goes along +Z and moves to the
/// left, to the right, up, and down. The path also gives the shape of the
/// tunnel: the room at each side changes along the course. The course and
/// the wall use this path.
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

    [Header("Tunnel shape")]
    [Tooltip("Extra room on the left and on the right of the flight area: smallest and largest. Each side changes along the course.")]
    public Vector2 extraWidth = new Vector2(0f, 6f);
    [Tooltip("Extra room below and above the flight area: smallest and largest.")]
    public Vector2 extraHeight = new Vector2(0f, 4f);
    [Tooltip("Length of one full change of the tunnel shape: the long wave, and the short wave.")]
    public Vector2 shapeLength = new Vector2(230f, 95f);

    [Header("Gates")]
    [Tooltip("The path is straight for this distance after the start gate and before the finish gate.")]
    public float straightAtGates = 50f;
    [Tooltip("The shifts grow to their full size across this distance.")]
    public float blendDistance = 150f;

    float[] phases;
    float[] shapePhases;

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

    /// <summary>
    /// The extra room at each side of the flight area, at a position along Z:
    /// left, right, bottom, top. The values are never negative, so the tunnel
    /// is never smaller than the flight area.
    /// </summary>
    public Vector4 ExtraRoomAt(float z)
    {
        if (shapePhases == null)
        {
            var random = new System.Random(seed + 1);
            shapePhases = new float[8];
            for (int i = 0; i < shapePhases.Length; i++) shapePhases[i] = (float)random.NextDouble() * Mathf.PI * 2f;
        }
        return new Vector4(
            Mathf.Lerp(extraWidth.x, extraWidth.y, Shape(z, 0)),
            Mathf.Lerp(extraWidth.x, extraWidth.y, Shape(z, 2)),
            Mathf.Lerp(extraHeight.x, extraHeight.y, Shape(z, 4)),
            Mathf.Lerp(extraHeight.x, extraHeight.y, Shape(z, 6)));
    }

    /// <summary>A smooth value from 0 to 1 that changes along Z. Each side uses its own two waves.</summary>
    float Shape(float z, int side)
    {
        float a = shapeLength.x > 0f ? Mathf.Sin(z / shapeLength.x * Mathf.PI * 2f + shapePhases[side]) : 0f;
        float b = shapeLength.y > 0f ? Mathf.Sin(z / shapeLength.y * Mathf.PI * 2f + shapePhases[side + 1]) : 0f;
        return Mathf.Clamp01(0.5f + 0.3f * a + 0.2f * b);
    }

    static float Wave(float distance, float shift, float length, float phase) =>
        length > 0f ? shift * Mathf.Sin(distance / length * Mathf.PI * 2f + phase) : 0f;
}
