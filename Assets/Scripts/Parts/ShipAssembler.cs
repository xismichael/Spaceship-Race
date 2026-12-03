using UnityEngine;

/// <summary>
/// Builds the look of the ship. The hull has one mount point for each part
/// category. Each part model is a prefab with its origin at the joint, so it
/// attaches at the mount point with no offset. To replace a model, change the
/// prefab of the part. Nothing else changes.
/// </summary>
public class ShipAssembler : MonoBehaviour
{
    public PartCatalog catalog;

    [Header("Mount points on the hull")]
    public Transform engineMount;
    public Transform wingsMount;
    public Transform accessoryMount;

    [Tooltip("Build the ship from the saved selection when the scene starts.")]
    public bool buildOnAwake = true;

    void Awake()
    {
        if (buildOnAwake) BuildFromLoadout();
    }

    /// <summary>Attaches the model of each selected part.</summary>
    [ContextMenu("Build from saved selection")]
    public void BuildFromLoadout()
    {
        foreach (PartCategory category in System.Enum.GetValues(typeof(PartCategory)))
            SetPart(category, ShipLoadout.GetPart(catalog, category));
    }

    /// <summary>Replaces the model on the mount point of one category.</summary>
    public void SetPart(PartCategory category, ShipPart part)
    {
        Transform mount = GetMount(category);
        if (mount == null) return;

        for (int i = mount.childCount - 1; i >= 0; i--)
        {
            GameObject old = mount.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(old); else DestroyImmediate(old);
        }

        if (part != null && part.prefab != null) Instantiate(part.prefab, mount, false);
    }

    Transform GetMount(PartCategory category)
    {
        switch (category)
        {
            case PartCategory.Engine: return engineMount;
            case PartCategory.Wings: return wingsMount;
            default: return accessoryMount;
        }
    }
}
