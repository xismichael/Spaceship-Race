using UnityEngine;

/// <summary>
/// Marks a cluster as an obstacle. When the ship touches one of its boxes,
/// the ship speed goes down to a fixed value.
/// </summary>
public class Obstacle : MonoBehaviour
{
    [Tooltip("Speed of the ship after a hit, in units per second. The value is the same for a normal ship and a boosted ship, so a hit during a boost costs more.")]
    [Min(0f)] public float speedAfterHit = 5f;
}
