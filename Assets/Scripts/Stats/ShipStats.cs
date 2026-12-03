using UnityEngine;

/// <summary>
/// The four stats of a ship, in points. A ship with no parts has 1 point in
/// each stat. Parts add points. There is no upper limit.
/// This type knows nothing about parts and nothing about the race.
/// </summary>
[System.Serializable]
public struct ShipStats
{
    /// <summary>The value of each stat on a ship with no parts.</summary>
    public const float Base = 1f;
    /// <summary>The number of stats. Use it with <see cref="Get"/>.</summary>
    public const int Count = 4;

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

    /// <summary>A ship with no parts.</summary>
    public static ShipStats BaseShip => new ShipStats(Base, Base, Base, Base);

    /// <summary>A balanced ship. The race uses it when no ship was built.</summary>
    public static ShipStats Default => new ShipStats(4f, 4f, 4f, 4f);

    public static ShipStats operator +(ShipStats a, ShipStats b) =>
        new ShipStats(a.topSpeed + b.topSpeed, a.acceleration + b.acceleration, a.handling + b.handling, a.weight + b.weight);

    /// <summary>The sum of the four stats.</summary>
    public float Total => topSpeed + acceleration + handling + weight;

    /// <summary>One stat by its number: 0 Top Speed, 1 Acceleration, 2 Handling, 3 Weight.</summary>
    public float Get(int index)
    {
        switch (index)
        {
            case 0: return topSpeed;
            case 1: return acceleration;
            case 2: return handling;
            default: return weight;
        }
    }

    /// <summary>The number of points above the base value. Not less than 0.</summary>
    public static float PointsAboveBase(float stat) => Mathf.Max(0f, stat - Base);
}
