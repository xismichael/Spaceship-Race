using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The list of all parts in the game, and the stats of a ship with no parts.
/// It adds the points of the selected parts to get the ship stats.
/// </summary>
[CreateAssetMenu(fileName = "PartCatalog", menuName = "Spaceship/Part Catalog")]
public class PartCatalog : ScriptableObject
{
    [Tooltip("The stats of a ship with no parts.")]
    public ShipStats baseStats = ShipStats.BaseShip;
    [Tooltip("The total number of points that each part gives. Each part divides them between the stats.")]
    public int pointsPerPart = 4;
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

    /// <summary>The stats of a ship with the given parts. There is no upper limit.</summary>
    public ShipStats Combine(IEnumerable<ShipPart> selectedParts)
    {
        ShipStats total = baseStats;
        foreach (ShipPart part in selectedParts)
            if (part != null) total += part.statChange;
        return total;
    }

    /// <summary>The largest value that each stat can have, with the best part of each category.</summary>
    public ShipStats LargestPossible()
    {
        ShipStats total = baseStats;
        foreach (PartCategory category in System.Enum.GetValues(typeof(PartCategory)))
        {
            var best = new float[ShipStats.Count];
            foreach (ShipPart part in GetParts(category))
                for (int i = 0; i < ShipStats.Count; i++)
                    best[i] = Mathf.Max(best[i], part.statChange.Get(i));
            total += new ShipStats(best[0], best[1], best[2], best[3]);
        }
        return total;
    }

    /// <summary>Tells you in the Editor when a part does not obey the points rule.</summary>
    void OnValidate()
    {
        if (parts == null) return;
        foreach (ShipPart part in parts)
        {
            if (part == null) continue;
            ShipStats s = part.statChange;
            bool negative = s.topSpeed < 0f || s.acceleration < 0f || s.handling < 0f || s.weight < 0f;
            if (negative || !Mathf.Approximately(s.Total, pointsPerPart))
                Debug.LogWarning($"Part '{part.displayName}' gives {s.Total} points. Each part must give {pointsPerPart} points, with no negative values.", part);
        }
    }
}
