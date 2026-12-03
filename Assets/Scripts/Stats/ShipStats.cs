using UnityEngine;

/// <summary>
/// The four stats of a ship. Each stat goes from 1 to 5.
/// This type knows nothing about parts and nothing about the race.
/// </summary>
[System.Serializable]
public struct ShipStats
{
    public const float Min = 1f;
    public const float Max = 5f;

    public float topSpeed;
    public float acceleration;
    public float handling;
    public float weight;

    public ShipStats(float topSpeed, float acceleration, float handling, float weight)
    {
        this.topSpeed = topSpeed;
        this.acceleration = acceleration;
        this.handling = handling;
        this.weight = weight;
    }

    /// <summary>A ship with all stats in the middle.</summary>
    public static ShipStats Default => new ShipStats(3f, 3f, 3f, 3f);

    public static ShipStats operator +(ShipStats a, ShipStats b) =>
        new ShipStats(a.topSpeed + b.topSpeed, a.acceleration + b.acceleration, a.handling + b.handling, a.weight + b.weight);

    /// <summary>The same stats, with each value inside the range 1 to 5.</summary>
    public ShipStats Clamped() => new ShipStats(
        Mathf.Clamp(topSpeed, Min, Max),
        Mathf.Clamp(acceleration, Min, Max),
        Mathf.Clamp(handling, Min, Max),
        Mathf.Clamp(weight, Min, Max));

    /// <summary>Changes a stat value (1 to 5) into a fraction (0 to 1).</summary>
    public static float Fraction(float stat) => Mathf.InverseLerp(Min, Max, stat);
}
