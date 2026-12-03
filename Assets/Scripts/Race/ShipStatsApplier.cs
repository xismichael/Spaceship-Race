using UnityEngine;

/// <summary>
/// Changes the ship stats (1 to 5) into the flight numbers of the ship
/// controller. This is the only place where a stat gets its meaning in the
/// race. To change the balance, change the ranges here.
/// </summary>
[RequireComponent(typeof(ShipController))]
public class ShipStatsApplier : MonoBehaviour
{
    [Header("Top Speed: forward speed")]
    public Vector2 forwardSpeed = new Vector2(34f, 46f);

    [Header("Acceleration: speed gain per second")]
    public Vector2 acceleration = new Vector2(10f, 22f);

    [Header("Handling: steering")]
    public Vector2 steerSpeed = new Vector2(12f, 24f);
    public Vector2 steerResponse = new Vector2(4f, 8f);

    [Header("Weight: light to heavy")]
    [Tooltip("A heavy ship keeps more speed after a hit.")]
    public Vector2 hitSpeedScale = new Vector2(0.6f, 1.5f);
    [Tooltip("A heavy ship steers more slowly.")]
    public Vector2 steerScale = new Vector2(1.1f, 0.9f);

    void Awake()
    {
        Apply(ActiveShipStats.Current);
    }

    /// <summary>Sets the flight numbers of the ship from the stats.</summary>
    public void Apply(ShipStats stats)
    {
        var ship = GetComponent<ShipController>();
        float weight = ShipStats.Fraction(stats.weight);

        ship.forwardSpeed = Blend(forwardSpeed, stats.topSpeed);
        ship.acceleration = Blend(acceleration, stats.acceleration);
        ship.steerSpeed = Blend(steerSpeed, stats.handling) * Mathf.Lerp(steerScale.x, steerScale.y, weight);
        ship.steerResponse = Blend(steerResponse, stats.handling);
        ship.hitSpeedScale = Mathf.Lerp(hitSpeedScale.x, hitSpeedScale.y, weight);
    }

    static float Blend(Vector2 range, float stat) => Mathf.Lerp(range.x, range.y, ShipStats.Fraction(stat));
}
