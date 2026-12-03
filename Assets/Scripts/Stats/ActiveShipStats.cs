using UnityEngine;

/// <summary>
/// The stats of the ship that the player flies. The builder writes them and
/// the race reads them. The race thus needs no knowledge of the parts.
/// The stats are saved, so they stay after the game closes.
/// </summary>
public static class ActiveShipStats
{
    const string Prefix = "ShipStats_";

    static bool loaded;
    static ShipStats current;

    public static ShipStats Current
    {
        get
        {
            if (!loaded)
            {
                ShipStats fallback = ShipStats.Default;
                current = new ShipStats(
                    PlayerPrefs.GetFloat(Prefix + "TopSpeed", fallback.topSpeed),
                    PlayerPrefs.GetFloat(Prefix + "Acceleration", fallback.acceleration),
                    PlayerPrefs.GetFloat(Prefix + "Handling", fallback.handling),
                    PlayerPrefs.GetFloat(Prefix + "Weight", fallback.weight)).Clamped();
                loaded = true;
            }
            return current;
        }
        set
        {
            current = value.Clamped();
            loaded = true;
            PlayerPrefs.SetFloat(Prefix + "TopSpeed", current.topSpeed);
            PlayerPrefs.SetFloat(Prefix + "Acceleration", current.acceleration);
            PlayerPrefs.SetFloat(Prefix + "Handling", current.handling);
            PlayerPrefs.SetFloat(Prefix + "Weight", current.weight);
            PlayerPrefs.Save();
        }
    }
}
