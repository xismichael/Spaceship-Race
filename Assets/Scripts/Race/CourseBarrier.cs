using UnityEngine;

/// <summary>
/// Shows the limits of the flight area as a tunnel of four walls along the
/// course path. The walls are a picture only: the ship controller stops the
/// ship at the limits. The barrier shader makes the walls bright near the ship.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CourseBarrier : MonoBehaviour
{
    static readonly int ShipPositionId = Shader.PropertyToID("_RaceShipPosition");

    public CoursePath path;
    [Tooltip("The ship. The walls are bright near it.")]
    public Transform target;
    [Tooltip("Half-size of the tunnel (X, Y): the ship limits plus half the size of the ship.")]
    public Vector2 halfSize = new Vector2(15.9f, 8.9f);
    [Tooltip("Length of one piece of wall. A small value gives smooth curves.")]
    public float segmentLength = 5f;
    [Tooltip("The tunnel starts before the start gate and stops after the finish gate by this distance.")]
    public float extraLength = 60f;

    void Awake()
    {
        Build();
    }

    void Update()
    {
        if (target != null) Shader.SetGlobalVector(ShipPositionId, target.position);
    }

    [ContextMenu("Build")]
    public void Build()
    {
        if (path == null || path.startGate == null || path.finishGate == null) return;

        float firstZ = path.startGate.position.z - extraLength;
        float lastZ = path.finishGate.position.z + extraLength;
        int rings = Mathf.Max(2, Mathf.CeilToInt((lastZ - firstZ) / Mathf.Max(segmentLength, 0.5f)) + 1);

        // The four corners of the tunnel, in order around it. Wall i goes from corner i to corner i + 1.
        Vector2[] corners =
        {
            new Vector2(-halfSize.x, -halfSize.y), new Vector2(halfSize.x, -halfSize.y),
            new Vector2(halfSize.x, halfSize.y), new Vector2(-halfSize.x, halfSize.y),
        };

        var vertices = new Vector3[rings * 8];
        var uvs = new Vector2[rings * 8];
        var triangles = new int[(rings - 1) * 24];

        for (int ring = 0; ring < rings; ring++)
        {
            float z = Mathf.Lerp(firstZ, lastZ, ring / (float)(rings - 1));
            Vector2 center = path.CenterAt(z);
            float around = 0f;
            for (int wall = 0; wall < 4; wall++)
            {
                Vector2 a = corners[wall], b = corners[(wall + 1) % 4];
                float width = (b - a).magnitude;
                int v = ring * 8 + wall * 2;
                vertices[v] = transform.InverseTransformPoint(new Vector3(center.x + a.x, center.y + a.y, z));
                vertices[v + 1] = transform.InverseTransformPoint(new Vector3(center.x + b.x, center.y + b.y, z));
                // U goes around the tunnel and V goes along it, in world units.
                uvs[v] = new Vector2(around, z);
                uvs[v + 1] = new Vector2(around + width, z);
                around += width;

                if (ring == rings - 1) continue;
                int t = (ring * 4 + wall) * 6;
                triangles[t] = v; triangles[t + 1] = v + 8; triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1; triangles[t + 4] = v + 8; triangles[t + 5] = v + 9;
            }
        }

        var mesh = new Mesh { name = "Course barrier" };
        mesh.indexFormat = vertices.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        mesh.hideFlags = HideFlags.DontSave;
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
