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
    public float baseForwardSpeed = 26f;
    public float forwardSpeedPerPoint = 3f;

    [Header("Acceleration: speed gain per second, and boost strength")]
    public float baseAcceleration = 6f;
    public float accelerationPerPoint = 3.5f;
    [Tooltip("Speed during a boost, as a multiple of the normal speed.")]
    public float baseBoostMultiplier = 1.15f;
    public float boostMultiplierPerPoint = 0.125f;

    [Header("Handling: steering")]
    public float baseSteerSpeed = 7f;
    public float steerSpeedPerPoint = 2.25f;
    public float baseSteerResponse = 3f;
    public float steerResponsePerPoint = 1f;

    [Header("Weight: momentum")]
    [Tooltip("Length of a boost in seconds. A heavy ship keeps the boost speed longer.")]
    public float baseBoostSeconds = 0.5f;
    public float boostSecondsPerPoint = 0.4f;
    [Tooltip("After a hit, the ship stays slow for this many seconds. A heavy ship accelerates again sooner.")]
    public float baseStunSeconds = 2.4f;
    public float stunSecondsLessPerPoint = 0.25f;
    [Tooltip("The stun never goes below this time.")]
    public float smallestStunSeconds = 0.1f;
    [Tooltip("The ship cannot get a second hit during the stun, and for this many seconds after it.")]
    public float safeSecondsAfterStun = 0.5f;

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
        ship.boostSpeedMultiplier = baseBoostMultiplier + boostMultiplierPerPoint * acceleration;
        ship.steerSpeed = baseSteerSpeed + steerSpeedPerPoint * handling;
        ship.steerResponse = baseSteerResponse + steerResponsePerPoint * handling;
        ship.boostSeconds = baseBoostSeconds + boostSecondsPerPoint * weight;
        ship.stunSecondsAfterHit = Mathf.Max(smallestStunSeconds, baseStunSeconds - stunSecondsLessPerPoint * weight);
        ship.safeSecondsAfterHit = ship.stunSecondsAfterHit + safeSecondsAfterStun;
    }
}
