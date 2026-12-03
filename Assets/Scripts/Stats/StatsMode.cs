using UnityEngine;

/// <summary>Where the stats of the ship come from.</summary>
public enum StatsMode
{
    /// <summary>The selected parts give the stats.</summary>
    Parts,
    /// <summary>The player assigns the points by hand. The parts change the look only.</summary>
    Points
}

/// <summary>The stats mode that the player selected. It is saved.</summary>
public static class StatsModeSetting
{
    const string Key = "StatsMode";

    public static StatsMode Current
    {
        get => (StatsMode)PlayerPrefs.GetInt(Key, (int)StatsMode.Parts);
        set
        {
            PlayerPrefs.SetInt(Key, (int)value);
            PlayerPrefs.Save();
        }
    }
}
