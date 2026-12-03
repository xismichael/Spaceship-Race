using UnityEngine;

/// <summary>
/// A start gate or a finish gate. It tells the race manager when the ship
/// goes through its trigger collider.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Gate : MonoBehaviour
{
    public enum GateType { Start, Finish }

    public GateType type = GateType.Start;
    public RaceManager raceManager;

    void OnTriggerEnter(Collider other)
    {
        if (raceManager == null) return;
        if (other.GetComponentInParent<ShipController>() == null) return;
        raceManager.GatePassed(type);
    }
}
