using UnityEngine;

/// <summary>
/// Moves small objects around a part, as an effect. The objects can turn
/// around an axis, or go along a line. The objects keep their direction:
/// they do not rotate. Each part sets its own numbers, so each part has its
/// own motion.
/// </summary>
public class PartMotion : MonoBehaviour
{
    public enum Kind
    {
        /// <summary>The objects turn around an axis.</summary>
        Orbit,
        /// <summary>The objects go along a line, then start again. They are small at the two ends.</summary>
        LineLoop,
        /// <summary>The objects go along a line and back.</summary>
        LineBackAndForth
    }

    public Kind kind = Kind.Orbit;
    [Tooltip("The objects that move.")]
    public Transform[] items;
    [Tooltip("The centre of the motion of each object, in the space of this object.")]
    public Vector3[] centers;
    [Tooltip("The start point of each object in the cycle, from 0 to 1.")]
    public float[] phases;
    [Tooltip("Full cycles in each second.")]
    public float cyclesPerSecond = 1f;

    [Header("Orbit")]
    public Vector3 axis = Vector3.up;
    [Tooltip("The two radii of the orbit. Different values give an oval.")]
    public Vector2 radius = Vector2.one;

    [Header("Line")]
    [Tooltip("The full line, from its start to its end. The centre of the object is the middle of the line.")]
    public Vector3 line = Vector3.forward;

    Vector3[] sizes;

    void Awake()
    {
        if (items == null) return;
        sizes = new Vector3[items.Length];
        for (int i = 0; i < items.Length; i++)
            if (items[i] != null) sizes[i] = items[i].localScale;
    }

    void Update()
    {
        if (items == null || centers == null || phases == null || sizes == null) return;

        // Two directions at right angles to the axis.
        Vector3 n = axis.sqrMagnitude > 0f ? axis.normalized : Vector3.up;
        Vector3 u = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.forward : Vector3.up).normalized;
        Vector3 v = Vector3.Cross(n, u);

        for (int i = 0; i < items.Length && i < centers.Length && i < phases.Length; i++)
        {
            if (items[i] == null) continue;
            float cycle = Mathf.Repeat(Time.time * cyclesPerSecond + phases[i], 1f);
            Vector3 offset;
            float size = 1f;

            switch (kind)
            {
                case Kind.Orbit:
                    float angle = cycle * Mathf.PI * 2f;
                    offset = u * (Mathf.Cos(angle) * radius.x) + v * (Mathf.Sin(angle) * radius.y);
                    break;
                case Kind.LineLoop:
                    offset = line * (cycle - 0.5f);
                    size = Mathf.Sin(cycle * Mathf.PI);
                    break;
                default:
                    offset = line * (Mathf.PingPong(cycle * 2f, 1f) - 0.5f);
                    break;
            }

            items[i].localPosition = centers[i] + offset;
            items[i].localScale = sizes[i] * size;
        }
    }
}
