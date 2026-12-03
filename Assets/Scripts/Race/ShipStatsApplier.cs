using UnityEngine;

/// <summary>
/// Changes the ship stats (points) into the flight numbers of the ship
/// controller. This is the only place where a stat gets its meaning in the
/// race. Each stat has a value for a ship with no parts, and a change for
/// each point above that. There is no upper limit.
/// To change the balance, change the numbers here.
/// </summary>
[RequireComponent(typeof(ShipController))]
public class ShipStatsApplier : MonoBehaviour
{
    [Header("Top Speed: forward speed")]
    public float baseForwardSpeed = 34f;
    public float forwardSpeedPerPoint = 2.5f;

    [Header("Acceleration: speed gain per second")]
    public float baseAcceleration = 10f;
    public float accelerationPerPoint = 2.5f;

    [Header("Handling: steering")]
    public float baseSteerSpeed = 12f;
    public float steerSpeedPerPoint = 2.5f;
    public float baseSteerResponse = 4f;
    public float steerResponsePerPoint = 0.8f;

    [Header("Weight: light to heavy")]
    [Tooltip("A heavy ship keeps more speed after a hit.")]
    public float baseHitSpeedScale = 0.6f;
    public float hitSpeedScalePerPoint = 0.2f;
    [Tooltip("A heavy ship steers more slowly. Each point removes this fraction of the steer speed.")]
    public float steerLossPerPoint = 0.03f;
    [Tooltip("The steer speed never goes below this fraction.")]
    public float smallestSteerScale = 0.6f;

    void Awake()
    {
        Apply(ActiveShipStats.Current);
    }

    /// <summary>Sets the flight numbers of the ship from the stats.</summary>
    public void Apply(ShipStats stats)
    {
        var ship = GetComponent<ShipController>();
        float speed = ShipStats.PointsAboveBase(stats.topSpeed);
        float acceleration = ShipStats.PointsAboveBase(stats.acceleration);
        float handling = ShipStats.PointsAboveBase(stats.handling);
        float weight = ShipStats.PointsAboveBase(stats.weight);

        float steerScale = Mathf.Max(smallestSteerScale, 1f - steerLossPerPoint * weight);

        ship.forwardSpeed = baseForwardSpeed + forwardSpeedPerPoint * speed;
        ship.acceleration = baseAcceleration + accelerationPerPoint * acceleration;
        ship.steerSpeed = (baseSteerSpeed + steerSpeedPerPoint * handling) * steerScale;
        ship.steerResponse = baseSteerResponse + steerResponsePerPoint * handling;
        ship.hitSpeedScale = baseHitSpeedScale + hitSpeedScalePerPoint * weight;
    }
}
