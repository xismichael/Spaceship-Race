using UnityEngine;

/// <summary>
/// The parts that the player selected, one for each category. It is saved,
/// so the selection stays after the game closes. The look of the ship comes
/// from here. The stats do not: see ActiveShipStats.
/// </summary>
public static class ShipLoadout
{
    static string Key(PartCategory category) => "SelectedPart_" + category;

    /// <summary>Position of the selected part in its category list.</summary>
    public static int GetIndex(PartCategory category) => PlayerPrefs.GetInt(Key(category), 0);

    public static void SetIndex(PartCategory category, int index)
    {
        PlayerPrefs.SetInt(Key(category), index);
    }

    /// <summary>The selected part of a category, or null if the category has no parts.</summary>
    public static ShipPart GetPart(PartCatalog catalog, PartCategory category)
    {
        if (catalog == null) return null;
        var parts = catalog.GetParts(category);
        if (parts.Count == 0) return null;
        return parts[Mathf.Clamp(GetIndex(category), 0, parts.Count - 1)];
    }
}
