using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a cluster of boxes in four stages:
/// 1. Make the original shape from equal cubes on a grid.
/// 2. Make some of the cubes larger or smaller.
/// 3. Fill the gaps that the smaller cubes leave.
/// 4. Add boxes of random shape around the cluster.
/// No box has a rotation. The same seed always gives the same cluster.
/// </summary>
public class CubeCluster : MonoBehaviour
{
    public enum Shape { Blob, Frame }

    [Tooltip("The same seed always gives the same cluster.")]
    public int seed = 1;

    [Header("1. Original shape")]
    public Shape shape = Shape.Blob;
    [Tooltip("Edge length of one grid cube.")]
    public float cellSize = 2f;
    [Tooltip("Blob: number of grid cubes. The blob grows in random directions.")]
    [Min(1)] public int blobCells = 8;
    [Tooltip("Frame: half of the width and height, in grid cubes.")]
    public Vector2Int frameHalfSize = new Vector2Int(9, 6);

    [Header("2. Larger and smaller pieces")]
    [Tooltip("Part of the cubes that change size (0 to 1).")]
    [Range(0f, 1f)] public float resizeChance = 0.6f;
    [Tooltip("Smallest and largest size, as a multiple of the grid cube.")]
    public Vector2 resizeRange = new Vector2(0.55f, 1.5f);

    [Header("4. Random boxes around the cluster")]
    [Min(0)] public int extraBoxes = 6;
    [Tooltip("Smallest and largest edge of an extra box, as a multiple of the grid cube. Each edge is different.")]
    public Vector2 extraSizeRange = new Vector2(0.25f, 1.1f);
    [Tooltip("Frame only: extra boxes stay out of the opening.")]
    public bool keepOpeningClear = true;

    [Header("Look")]
    [Tooltip("One material, or more. With 'checkered' on, the grid cubes use the materials in turn.")]
    public Material[] materials;
    public bool checkered;
    [Tooltip("Give each box a trigger collider, so the ship can detect a hit.")]
    public bool addColliders = true;

    /// <summary>The box around all pieces of the cluster, in local space.</summary>
    public Bounds LocalBounds { get; private set; }

    struct Box
    {
        public Vector3 center;
        public Vector3 size;
        public int material;
    }

    static readonly Vector3Int[] Axes =
    {
        Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down, Vector3Int.forward, Vector3Int.back
    };

    static Mesh cubeMesh;

    void Awake()
    {
        // Clusters that were built in the Editor keep their saved boxes.
        if (transform.childCount == 0) Generate();
    }

    [ContextMenu("Generate")]
    public void Generate()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child); else DestroyImmediate(child);
        }

        var random = new System.Random(seed);

        // Stage 1: the original shape, as a list of grid cells.
        List<Vector3Int> cells = shape == Shape.Frame ? FrameCells() : BlobCells(random);
        var cellIndex = new Dictionary<Vector3Int, int>();
        for (int i = 0; i < cells.Count; i++) cellIndex[cells[i]] = i;

        // Stage 2: one cube for each cell. Some become larger or smaller.
        var scale = new float[cells.Count];
        var boxes = new List<Box>();
        int materialCount = materials != null ? materials.Length : 0;
        for (int i = 0; i < cells.Count; i++)
        {
            scale[i] = Next(random) < resizeChance ? Mathf.Lerp(resizeRange.x, resizeRange.y, Next(random)) : 1f;
            boxes.Add(new Box
            {
                center = (Vector3)cells[i] * cellSize,
                size = Vector3.one * (cellSize * scale[i]),
                material = checkered && materialCount > 0 ? i % materialCount : 0
            });
        }
        int gridBoxCount = boxes.Count;

        // Stage 3: fill the gap between two neighbour cubes that do not touch.
        for (int i = 0; i < cells.Count; i++)
        {
            foreach (Vector3Int axis in Axes)
            {
                if (axis.x + axis.y + axis.z < 0) continue; // Each pair one time only.
                if (!cellIndex.TryGetValue(cells[i] + axis, out int j)) continue;

                float gap = cellSize * (1f - (scale[i] + scale[j]) * 0.5f);
                if (gap <= 0.001f) continue;

                // The filler goes a small distance into the two cubes.
                float embed = cellSize * 0.15f;
                float cross = cellSize * Mathf.Min(scale[i], scale[j]) * Mathf.Lerp(0.6f, 0.95f, Next(random));
                Vector3 direction = axis;
                Vector3 gapStart = boxes[i].center + direction * (cellSize * scale[i] * 0.5f);
                Vector3 size = Vector3.one * cross;
                size -= Vector3.Scale(size, Abs(direction));
                size += Abs(direction) * (gap + embed * 2f);

                boxes.Add(new Box { center = gapStart + direction * (gap * 0.5f), size = size, material = boxes[i].material });
            }
        }

        // Stage 4: boxes of random shape on the surface of the grid cubes.
        Vector2 opening = new Vector2(frameHalfSize.x - 0.5f, frameHalfSize.y - 0.5f) * cellSize;
        int added = 0;
        for (int attempt = 0; attempt < extraBoxes * 10 && added < extraBoxes; attempt++)
        {
            Box host = boxes[random.Next(gridBoxCount)];
            Vector3 direction = Axes[random.Next(Axes.Length)];
            Vector3 size = new Vector3(
                Mathf.Lerp(extraSizeRange.x, extraSizeRange.y, Next(random)),
                Mathf.Lerp(extraSizeRange.x, extraSizeRange.y, Next(random)),
                Mathf.Lerp(extraSizeRange.x, extraSizeRange.y, Next(random))) * cellSize;

            // On the face of the host, a small distance into it, at a random place on the face.
            float along = host.size.x * 0.5f + Vector3.Dot(size, Abs(direction)) * 0.35f;
            Vector3 slide = new Vector3(Next(random) - 0.5f, Next(random) - 0.5f, Next(random) - 0.5f) * host.size.x;
            slide -= direction * Vector3.Dot(slide, direction);
            Vector3 center = host.center + direction * along + slide;

            if (shape == Shape.Frame && keepOpeningClear
                && Mathf.Abs(center.x) - size.x * 0.5f < opening.x
                && Mathf.Abs(center.y) - size.y * 0.5f < opening.y)
                continue;

            boxes.Add(new Box { center = center, size = size, material = host.material });
            added++;
        }

        var bounds = new Bounds(boxes[0].center, boxes[0].size);
        foreach (Box box in boxes)
        {
            Material material = materialCount > 0 ? materials[box.material % materialCount] : null;
            CreateBox(transform, box.center, box.size, material, addColliders);
            bounds.Encapsulate(new Bounds(box.center, box.size));
        }
        LocalBounds = bounds;
    }

    /// <summary>The cells of a rectangular frame in the XY plane, in order around the frame.</summary>
    List<Vector3Int> FrameCells()
    {
        var cells = new List<Vector3Int>();
        int w = frameHalfSize.x, h = frameHalfSize.y;
        for (int x = -w; x <= w; x++) cells.Add(new Vector3Int(x, h, 0));
        for (int y = h - 1; y >= -h; y--) cells.Add(new Vector3Int(w, y, 0));
        for (int x = w - 1; x >= -w; x--) cells.Add(new Vector3Int(x, -h, 0));
        for (int y = -h + 1; y <= h - 1; y++) cells.Add(new Vector3Int(-w, y, 0));
        return cells;
    }

    /// <summary>A connected group of cells that grows in random directions from the centre.</summary>
    List<Vector3Int> BlobCells(System.Random random)
    {
        var cells = new List<Vector3Int> { Vector3Int.zero };
        var used = new HashSet<Vector3Int> { Vector3Int.zero };
        for (int attempt = 0; attempt < blobCells * 20 && cells.Count < blobCells; attempt++)
        {
            Vector3Int cell = cells[random.Next(cells.Count)] + Axes[random.Next(Axes.Length)];
            if (used.Add(cell)) cells.Add(cell);
        }
        return cells;
    }

    static GameObject CreateBox(Transform parent, Vector3 localPosition, Vector3 size, Material material, bool collider)
    {
        if (cubeMesh == null) cubeMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

        var box = new GameObject("Box");
        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPosition;
        box.transform.localScale = size;
        box.AddComponent<MeshFilter>().sharedMesh = cubeMesh;
        var meshRenderer = box.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // A trigger collider: the ship detects the touch, but physics does not push it.
        if (collider) box.AddComponent<BoxCollider>().isTrigger = true;
        return box;
    }

    static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    static float Next(System.Random random) => (float)random.NextDouble();
}
