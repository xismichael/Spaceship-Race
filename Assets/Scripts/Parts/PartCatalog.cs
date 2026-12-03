using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The list of all parts in the game, and the stats of a ship with no parts.
/// It adds the stat changes of the selected parts to get the ship stats.
/// </summary>
[CreateAssetMenu(fileName = "PartCatalog", menuName = "Spaceship/Part Catalog")]
public class PartCatalog : ScriptableObject
{
    [Tooltip("The stats of a ship before the parts change them.")]
    public ShipStats baseStats = ShipStats.Default;
    public ShipPart[] parts;

    /// <summary>All parts of one category, in the order of the list.</summary>
    public List<ShipPart> GetParts(PartCategory category)
    {
        var result = new List<ShipPart>();
        if (parts == null) return result;
        foreach (ShipPart part in parts)
            if (part != null && part.category == category) result.Add(part);
        return result;
    }

    /// <summary>The stats of a ship with the given parts, each from 1 to 5.</summary>
    public ShipStats Combine(IEnumerable<ShipPart> selectedParts)
    {
        ShipStats total = baseStats;
        foreach (ShipPart part in selectedParts)
            if (part != null) total += part.statChange;
        return total.Clamped();
    }
}
