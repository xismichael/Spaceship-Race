using UnityEngine;

/// <summary>
/// A ring that makes the ship faster for a short time when the ship flies
/// through its opening. Each ring works one time.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class BoostRing : MonoBehaviour
{
    [Tooltip("Speed during the boost, as a multiple of the normal speed.")]
    public float speedMultiplier = 1.6f;
    [Tooltip("Length of the boost in seconds.")]
    public float duration = 2f;
    [Tooltip("The ring changes to this material after use.")]
    public Material usedMaterial;

    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (used) return;
        ShipController ship = other.GetComponentInParent<ShipController>();
        if (ship == null) return;

        used = true;
        ship.Boost(speedMultiplier, duration);

        if (usedMaterial == null) return;
        foreach (MeshRenderer meshRenderer in GetComponentsInChildren<MeshRenderer>())
            meshRenderer.sharedMaterial = usedMaterial;
    }
}
