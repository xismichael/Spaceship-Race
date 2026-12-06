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

    [Header("Weight: the ship recovers from a hit")]
    [Tooltip("A heavy ship keeps more speed after a hit.")]
    public float baseHitSpeedScale = 0.6f;
    public float hitSpeedScalePerPoint = 0.2f;
    [Tooltip("After a hit, the ship stays slow for this many seconds. A heavy ship accelerates again sooner.")]
    public float baseStunSeconds = 0.5f;
    public float stunSecondsLessPerPoint = 0.05f;
    [Tooltip("The stun never goes below this time.")]
    public float smallestStunSeconds = 0.1f;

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

        ship.forwardSpeed = baseForwardSpeed + forwardSpeedPerPoint * speed;
        ship.acceleration = baseAcceleration + accelerationPerPoint * acceleration;
        ship.steerSpeed = baseSteerSpeed + steerSpeedPerPoint * handling;
        ship.steerResponse = baseSteerResponse + steerResponsePerPoint * handling;
        ship.hitSpeedScale = baseHitSpeedScale + hitSpeedScalePerPoint * weight;
        ship.stunSecondsAfterHit = Mathf.Max(smallestStunSeconds, baseStunSeconds - stunSecondsLessPerPoint * weight);
    }
}
