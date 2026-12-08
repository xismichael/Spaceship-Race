using UnityEngine;

/// <summary>
/// A ring that makes the ship faster for a short time when the ship flies
/// through its opening. Each ring works one time. The ship sets the strength
/// and the length of the boost.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class BoostRing : MonoBehaviour
{
    [Tooltip("The ring changes to this material after use.")]
    public Material usedMaterial;

    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (used) return;
        ShipController ship = other.GetComponentInParent<ShipController>();
        if (ship == null) return;

        used = true;
        ship.Boost();

        if (usedMaterial == null) return;
        foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>())
            meshRenderer.sharedMaterial = usedMaterial;
    }
}
