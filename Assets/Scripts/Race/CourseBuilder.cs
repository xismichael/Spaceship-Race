using UnityEngine;

/// <summary>
/// Puts obstacle clusters, boost rings, and scenery along the course between
/// the two gates. The same seed always gives the same course.
/// </summary>
public class CourseBuilder : MonoBehaviour
{
    [Tooltip("The same seed always gives the same course.")]
    public int seed = 7;

    [Header("Course")]
    public Transform startGate;
    public Transform finishGate;
    [Tooltip("The centre line of the course. Optional: without it, the course is straight.")]
    public CoursePath path;
    [Tooltip("Half-size of the area the ship can move in (X, Y), around the centre line.")]
    public Vector2 areaHalfSize = new Vector2(14f, 8f);
    [Tooltip("Empty distance after the start gate and before the finish gate.")]
    public Vector2 gateMargin = new Vector2(90f, 70f);

    [Header("Obstacles")]
    [Tooltip("Distance between rows of obstacles: at the start, and at the end of the course.")]
    public Vector2 rowSpacing = new Vector2(48f, 27f);
    [Tooltip("Grid cubes in one cluster: smallest and largest, at the end of the course.")]
    public Vector2Int clusterCells = new Vector2Int(4, 14);
    [Tooltip("Edge of one grid cube: smallest and largest.")]
    public Vector2 cellSize = new Vector2(1.3f, 2.3f);
    public Material obstacleMaterial;

    [Header("Free path")]
    [Tooltip("Half-size of the gap that stays open for the ship in each row (X, Y).")]
    public Vector2 gapHalfSize = new Vector2(4.2f, 2.8f);
    [Tooltip("Largest sideways move of the gap from one row to the next.")]
    public float gapStep = 4.5f;

    [Header("Boost rings")]
    [Tooltip("One ring after each group of this many rows. 0 = no rings.")]
    public int ringEveryRows = 4;
    public Material ringMaterial;
    public Material ringUsedMaterial;

    [Header("Scenery")]
    [Tooltip("Large clusters outside the flight area. The ship cannot hit them.")]
    public bool scenery = true;
    public Vector2 sceneryDistance = new Vector2(34f, 80f);

    public int ObstacleCount { get; private set; }
    public int RingCount { get; private set; }
    public int BoxCount { get; private set; }
    /// <summary>The centre of the open gap in each row. A ship that follows these points hits nothing.</summary>
    public System.Collections.Generic.List<Vector3> FreePath { get; } = new System.Collections.Generic.List<Vector3>();

    void Awake()
    {
        if (transform.childCount == 0) Build();
    }

    [ContextMenu("Clear")]
    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--) Remove(transform.GetChild(i).gameObject);
        ObstacleCount = RingCount = BoxCount = 0;
        FreePath.Clear();
    }

    [ContextMenu("Build (preview in the Editor)")]
    public void Build()
    {
        Clear();
        if (startGate == null || finishGate == null) return;

        var random = new System.Random(seed);
        float firstZ = startGate.position.z + gateMargin.x;
        float lastZ = finishGate.position.z - gateMargin.y;
        Vector2 gap = Vector2.zero;
        int row = 0;

        for (float z = firstZ; z < lastZ; row++)
        {
            // 0 at the start of the course, 1 at the end. The course gets harder.
            float progress = Mathf.InverseLerp(firstZ, lastZ, z);
            float spacing = Mathf.Lerp(rowSpacing.x, rowSpacing.y, progress);

            // The open gap moves a small distance in each row. The ship can follow it.
            gap.x = Mathf.Clamp(gap.x + Range(random, -gapStep, gapStep), -areaHalfSize.x * 0.8f, areaHalfSize.x * 0.8f);
            gap.y = Mathf.Clamp(gap.y + Range(random, -gapStep, gapStep), -areaHalfSize.y * 0.8f, areaHalfSize.y * 0.8f);

            Vector2 center = CenterAt(z);
            FreePath.Add(new Vector3(center.x + gap.x, center.y + gap.y, z));

            int clusters = 1 + (Next(random) < progress ? 1 : 0) + (Next(random) < progress * 0.6f ? 1 : 0);
            for (int i = 0; i < clusters; i++) AddObstacle(random, z, progress, gap);

            if (ringEveryRows > 0 && row % ringEveryRows == ringEveryRows - 1)
                AddRing(random, z + spacing * 0.5f);

            if (scenery) AddScenery(random, z);

            z += spacing;
        }
    }

    void AddObstacle(System.Random random, float z, float progress, Vector2 gap)
    {
        CubeCluster cluster = NewCluster("Obstacle", random);
        int largest = Mathf.RoundToInt(Mathf.Lerp(clusterCells.x + 3, clusterCells.y, progress));
        cluster.blobCells = random.Next(clusterCells.x, largest + 1);
        cluster.cellSize = Range(random, cellSize.x, cellSize.y);
        cluster.extraBoxes = 2 + cluster.blobCells / 2;
        cluster.materials = new[] { obstacleMaterial };
        cluster.addColliders = true;
        cluster.Generate();
        cluster.gameObject.SetActive(true);

        // Find a place where the cluster does not go into the open gap.
        Bounds bounds = cluster.LocalBounds;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            var position = new Vector3(
                Range(random, -areaHalfSize.x, areaHalfSize.x),
                Range(random, -areaHalfSize.y, areaHalfSize.y),
                z + Range(random, -5f, 5f));

            bool inGap = Mathf.Abs(position.x + bounds.center.x - gap.x) < bounds.extents.x + gapHalfSize.x
                      && Mathf.Abs(position.y + bounds.center.y - gap.y) < bounds.extents.y + gapHalfSize.y;
            if (inGap) continue;

            // The gap test uses positions around the centre line. Now move the cluster to the line.
            cluster.transform.localPosition = position + (Vector3)CenterAt(position.z);
            cluster.gameObject.AddComponent<Obstacle>();
            ObstacleCount++;
            BoxCount += cluster.transform.childCount;
            return;
        }

        Remove(cluster.gameObject);
    }

    void AddRing(System.Random random, float z)
    {
        CubeCluster cluster = NewCluster("BoostRing", random);
        cluster.shape = CubeCluster.Shape.Frame;
        cluster.cellSize = 1.5f;
        cluster.frameHalfSize = new Vector2Int(3, 2);
        cluster.resizeChance = 0.5f;
        cluster.resizeRange = new Vector2(0.7f, 1.25f);
        cluster.extraBoxes = 10;
        cluster.extraSizeRange = new Vector2(0.3f, 0.8f);
        cluster.materials = new[] { ringMaterial };
        cluster.addColliders = false;
        cluster.Generate();
        cluster.gameObject.SetActive(true);

        cluster.transform.localPosition = new Vector3(
            Range(random, -areaHalfSize.x * 0.75f, areaHalfSize.x * 0.75f),
            Range(random, -areaHalfSize.y * 0.7f, areaHalfSize.y * 0.7f),
            z) + (Vector3)CenterAt(z);

        // The trigger covers the opening of the frame.
        var trigger = cluster.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(
            (cluster.frameHalfSize.x * 2 - 1) * cluster.cellSize,
            (cluster.frameHalfSize.y * 2 - 1) * cluster.cellSize,
            2f);
        cluster.gameObject.AddComponent<BoostRing>().usedMaterial = ringUsedMaterial;

        RingCount++;
        BoxCount += cluster.transform.childCount;
    }

    void AddScenery(System.Random random, float z)
    {
        CubeCluster cluster = NewCluster("Scenery", random);
        cluster.blobCells = random.Next(4, 11);
        cluster.cellSize = Range(random, 3f, 6f);
        cluster.extraBoxes = 3 + cluster.blobCells / 2;
        cluster.materials = new[] { obstacleMaterial };
        cluster.addColliders = false;
        cluster.Generate();
        cluster.gameObject.SetActive(true);

        float angle = Range(random, 0f, Mathf.PI * 2f);
        float distance = Range(random, sceneryDistance.x, sceneryDistance.y);
        float sceneryZ = z + Range(random, -15f, 15f);
        cluster.transform.localPosition = new Vector3(
            Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance, sceneryZ) + (Vector3)CenterAt(sceneryZ);
        BoxCount += cluster.transform.childCount;
    }

    /// <summary>The centre of the course at a position along Z.</summary>
    Vector2 CenterAt(float z) => path != null ? path.CenterAt(z) : Vector2.zero;

    CubeCluster NewCluster(string name, System.Random random)
    {
        // The object stays inactive until its boxes exist. The cluster then
        // does not build itself a first time with the default settings.
        var clusterObject = new GameObject(name);
        clusterObject.SetActive(false);
        clusterObject.transform.SetParent(transform, false);
        var cluster = clusterObject.AddComponent<CubeCluster>();
        cluster.seed = random.Next();
        return cluster;
    }

    static void Remove(GameObject target)
    {
        if (Application.isPlaying) Destroy(target); else DestroyImmediate(target);
    }

    static float Next(System.Random random) => (float)random.NextDouble();

    static float Range(System.Random random, float min, float max) => Mathf.Lerp(min, max, Next(random));
}
