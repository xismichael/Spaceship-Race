using UnityEngine;

/// <summary>
/// The points that the player assigns to the stats by hand. The player has a
/// fixed number of points and can divide them freely between the stats.
/// This type knows nothing about parts. The points are saved.
/// </summary>
public static class CustomStats
{
    /// <summary>The total number of points that the player can assign.</summary>
    public const int Budget = 12;

    /// <summary>
    /// The largest number of points in one stat. The builder sets it, so that
    /// a ship from points cannot have a larger stat than a ship from parts.
    /// </summary>
    public static int MaxPerStat { get; set; } = Budget;

    const string Prefix = "CustomPoints_";

    static int[] points;

    static void Load()
    {
        if (points != null) return;
        points = new int[ShipStats.Count];
        int total = 0;
        for (int i = 0; i < ShipStats.Count; i++)
        {
            // Without saved points, the ship is balanced.
            points[i] = Mathf.Max(0, PlayerPrefs.GetInt(Prefix + i, Budget / ShipStats.Count));
            total += points[i];
        }
        if (total > Budget) Reset();
    }

    /// <summary>Makes the saved points obey the limit for one stat. Points above the limit become unused.</summary>
    public static void ApplyLimit()
    {
        Load();
        bool changed = false;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] <= MaxPerStat) continue;
            points[i] = MaxPerStat;
            changed = true;
        }
        if (changed) Save();
    }

    /// <summary>The points in one stat. See <see cref="ShipStats.Get"/> for the stat numbers.</summary>
    public static int Get(int stat)
    {
        Load();
        return points[stat];
    }

    /// <summary>The number of points that the player did not assign.</summary>
    public static int Left
    {
        get
        {
            Load();
            int total = 0;
            foreach (int p in points) total += p;
            return Budget - total;
        }
    }

    /// <summary>True if the stat can change by this amount (+1 or -1).</summary>
    public static bool CanChange(int stat, int amount)
    {
        Load();
        return points[stat] + amount >= 0 && points[stat] + amount <= MaxPerStat && amount <= Left;
    }

    /// <summary>Adds points to a stat, or removes points from it. Returns false if the rules do not permit it.</summary>
    public static bool Change(int stat, int amount)
    {
        if (!CanChange(stat, amount)) return false;
        points[stat] += amount;
        Save();
        return true;
    }

    /// <summary>Removes all points from all stats.</summary>
    public static void Reset()
    {
        points = new int[ShipStats.Count];
        Save();
    }

    /// <summary>The assigned points only, without the base ship.</summary>
    public static ShipStats Points
    {
        get
        {
            Load();
            return new ShipStats(points[0], points[1], points[2], points[3]);
        }
    }

    /// <summary>The stats of the ship: the base ship plus the assigned points.</summary>
    public static ShipStats Stats => ShipStats.BaseShip + Points;

    static void Save()
    {
        for (int i = 0; i < ShipStats.Count; i++) PlayerPrefs.SetInt(Prefix + i, points[i]);
        PlayerPrefs.Save();
    }
}
