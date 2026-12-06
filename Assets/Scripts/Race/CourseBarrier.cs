using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the wall of the course: a closed tunnel of boxes around the flight
/// area, along the course path. The tunnel has a random shape that changes
/// along the course. The same seed always gives the same tunnel.
///
/// The wall does not stop the ship. Each box is an obstacle with a trigger
/// collider, and the wall has no holes: the boxes of one ring overlap each
/// other, and the rings overlap along the course. Thus a ship that goes
/// through the wall always touches a box, at any speed and at any angle.
/// Some boxes are windows: they show the sky, but they are obstacles also.
/// To keep the frame rate high, only the rings near the ship are on.
/// </summary>
[RequireComponent(typeof(Obstacle))]
public class CourseBarrier : MonoBehaviour
{
    public CoursePath path;
    [Tooltip("The ship. Only the rings near it are on.")]
    public Transform target;
    public int seed = 7;

    [Header("Tunnel")]
    [Tooltip("Half-size of the flight area (X, Y) around the course path. No box is in this area.")]
    public Vector2 flightHalfSize = new Vector2(14f, 8f);
    [Tooltip("Half-size of the ship (X, Y). The boxes start at this distance outside the flight area.")]
    public Vector2 shipHalfSize = new Vector2(1.9f, 0.9f);
    [Tooltip("Extra distance from the flight area to the face of a box: smallest and largest. This gives the wall a rough face.")]
    public Vector2 gap = new Vector2(0.2f, 3.5f);
    [Tooltip("The tunnel starts before the start gate and stops after the finish gate by this distance.")]
    public float extraLength = 80f;

    [Header("Boxes")]
    [Tooltip("Distance between two boxes along the course and around the tunnel.")]
    public float boxSpacing = 8f;
    [Tooltip("Each box is larger than the spacing by this distance: smallest and largest. More than 0 closes the wall.")]
    public Vector2 overlap = new Vector2(1f, 3f);
    [Tooltip("Thickness of the wall: smallest and largest. The smallest must be more than the largest gap.")]
    public Vector2 thickness = new Vector2(5f, 8f);
    [Tooltip("Chance of a second, smaller box on the outer side of a wall box (0 to 1).")]
    [Range(0f, 1f)] public float extraBoxChance = 0.5f;
    public Material material;

    [Header("Windows")]
    [Tooltip("A window box uses this material. It shows the sky, and it is an obstacle as each other box is. Empty = no windows.")]
    public Material windowMaterial;
    [Tooltip("Part of the wall that is windows (0 to 1).")]
    [Range(0f, 0.6f)] public float windowPart = 0.25f;
    [Tooltip("Size of one group of windows: around the tunnel, and along the course.")]
    public Vector2 windowGroupSize = new Vector2(14f, 40f);

    [Header("View")]
    [Tooltip("Rings are on from this distance behind the ship to this distance in front of it.")]
    public Vector2 viewRange = new Vector2(60f, 600f);

    public int RingCount => rings.Count;
    public int BoxCount { get; private set; }
    public int WindowCount { get; private set; }

    // The rings in the order of their position along Z, for the view window.
    readonly List<GameObject> rings = new List<GameObject>();
    readonly List<float> ringZ = new List<float>();
    int firstOn, firstOff;
    static Mesh cubeMesh;

    void Awake()
    {
        if (transform.childCount == 0) Build();
    }

    [ContextMenu("Build")]
    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject old = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(old); else DestroyImmediate(old);
        }
        rings.Clear();
        ringZ.Clear();
        BoxCount = WindowCount = 0;
        firstOn = firstOff = 0;
        if (path == null || path.startGate == null || path.finishGate == null) return;

        var random = new System.Random(seed);
        float spacing = Mathf.Max(boxSpacing, 1f);
        float firstZ = path.startGate.position.z - extraLength;
        float lastZ = path.finishGate.position.z + extraLength;
        for (float z = firstZ; z < lastZ; z += spacing) AddRing(random, z, spacing);
    }

    /// <summary>One closed ring of boxes around the tunnel, at a position along Z.</summary>
    void AddRing(System.Random random, float z, float spacing)
    {
        var ring = new GameObject("Ring");
        ring.SetActive(false);
        ring.transform.SetParent(transform, false);

        // The wall planes: the limits of the flight area, plus the ship.
        Vector2 center = path.CenterAt(z);
        Vector4 extra = path.ExtraRoomAt(z);
        float left = center.x - flightHalfSize.x - extra.x - shipHalfSize.x;
        float right = center.x + flightHalfSize.x + extra.y + shipHalfSize.x;
        float bottom = center.y - flightHalfSize.y - extra.z - shipHalfSize.y;
        float top = center.y + flightHalfSize.y + extra.w + shipHalfSize.y;

        // Each side continues past the corners, so that the corners are closed.
        float corner = thickness.x;
        AddSide(random, ring.transform, z, spacing, left - corner, right + corner, bottom, Vector3.right, Vector3.down, 0, center.x);
        AddSide(random, ring.transform, z, spacing, left - corner, right + corner, top, Vector3.right, Vector3.up, 1, center.x);
        AddSide(random, ring.transform, z, spacing, bottom - corner, top + corner, left, Vector3.up, Vector3.left, 2, center.y);
        AddSide(random, ring.transform, z, spacing, bottom - corner, top + corner, right, Vector3.up, Vector3.right, 3, center.y);

        rings.Add(ring);
        ringZ.Add(z);
    }

    /// <summary>
    /// One side of a ring: a row of boxes from 'from' to 'to' along the axis
    /// 'along'. The inner face of each box is at 'plane' or farther out.
    /// </summary>
    void AddSide(System.Random random, Transform ring, float z, float spacing, float from, float to, float plane, Vector3 along, Vector3 outward, int side, float pathCenter)
    {
        int count = Mathf.Max(1, Mathf.CeilToInt((to - from) / spacing));
        float step = (to - from) / count;
        for (int i = 0; i < count; i++)
        {
            float width = step + Range(random, overlap.x, overlap.y);
            float length = spacing + Range(random, overlap.x, overlap.y);
            float depth = Range(random, thickness.x, thickness.y);
            float inner = plane;
            float free = Range(random, gap.x, gap.y);
            float alongCenter = from + step * (i + 0.5f);

            // Position: along the side, then out from the plane by the gap and half of the depth.
            float sign = outward.x + outward.y;
            Vector3 position = along * alongCenter + Abs(outward) * (inner + sign * (free + depth * 0.5f));
            position.z = z;
            Vector3 size = along * width + Abs(outward) * depth + Vector3.forward * length;

            // A window has the same shape and the same collider. Only the material is different.
            bool window = IsWindow(side, alongCenter - pathCenter, z);
            AddBox(ring, position, size, window ? windowMaterial : material);

            // A smaller box of random shape on the outer side. Not behind a window.
            if (Range(random, 0f, 1f) < extraBoxChance && !window)
            {
                Vector3 extraSize = new Vector3(Range(random, 2f, 6f), Range(random, 2f, 6f), Range(random, 2f, 6f));
                Vector3 extraPosition = position + outward * (depth * 0.5f + Vector3.Dot(extraSize, Abs(outward)) * 0.3f)
                    + along * Range(random, -width * 0.4f, width * 0.4f)
                    + Vector3.forward * Range(random, -length * 0.4f, length * 0.4f);
                AddBox(ring, extraPosition, extraSize, material);
            }
        }
    }

    /// <summary>
    /// True if the box at this place is a window. Smooth noise gives groups
    /// of windows, because a large opening shows more of the sky.
    /// </summary>
    bool IsWindow(int side, float along, float z)
    {
        if (windowMaterial == null || windowPart <= 0f) return false;
        float u = along / Mathf.Max(windowGroupSize.x, 1f) + side * 37.3f + seed * 0.731f + 100f;
        float v = z / Mathf.Max(windowGroupSize.y, 1f) + side * 11.7f + 100f;
        // Perlin noise is near 0.5 most of the time. This limit gives about the wanted part.
        return Mathf.PerlinNoise(u, v) > 0.5f + (0.5f - windowPart) * 0.5f;
    }

    void AddBox(Transform ring, Vector3 position, Vector3 size, Material boxMaterial)
    {
        if (cubeMesh == null) cubeMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        var box = new GameObject("Box");
        box.transform.SetParent(ring, false);
        box.transform.position = position;
        box.transform.localScale = size;
        box.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
        var meshRenderer = box.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = boxMaterial;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // A trigger collider: the ship detects the touch, but physics does not push it.
        box.AddComponent<BoxCollider>().isTrigger = true;
        BoxCount++;
        if (boxMaterial != material) WindowCount++;
    }

    void Update()
    {
        if (target == null) return;
        float from = target.position.z - viewRange.x;
        float to = target.position.z + viewRange.y;

        // The ship only goes to the front, so the window only moves to the front.
        while (firstOff < rings.Count && ringZ[firstOff] <= to)
        {
            if (ringZ[firstOff] >= from) rings[firstOff].SetActive(true);
            firstOff++;
        }
        while (firstOn < firstOff && ringZ[firstOn] < from)
        {
            rings[firstOn].SetActive(false);
            firstOn++;
        }
    }

    static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    static float Range(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
}
