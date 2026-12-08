using UnityEngine;

/// <summary>
/// Records one race of the study: the ship, the result, and the play time.
/// It writes one row for each race that started, also for a race that the
/// participant did not complete. Outside a study session it does nothing.
/// </summary>
public class StudyRace : MonoBehaviour
{
    public RaceManager raceManager;
    [Tooltip("The ship in the race. Its catalog gives the names of the parts.")]
    public ShipAssembler ship;

    // The ship of this race. Read at the start, because the scene objects are gone when a race stops early.
    string engine = "", wings = "", accessory = "";
    ShipStats stats;
    int raceNumber;
    bool written;
    bool active;

    void Start()
    {
        active = StudySession.Playing;
        if (!active) return;
        raceNumber = StudySession.RaceStarted();
        PartCatalog catalog = ship != null ? ship.catalog : null;
        engine = PartName(catalog, PartCategory.Engine);
        wings = PartName(catalog, PartCategory.Wings);
        accessory = PartName(catalog, PartCategory.Accessory);
        stats = ActiveShipStats.Current;
        if (raceManager != null) raceManager.RaceFinished += OnRaceFinished;
    }

    void Update()
    {
        if (active) StudySession.AddPlayTime(Time.unscaledDeltaTime, false);
    }

    void OnRaceFinished(float seconds)
    {
        StudySession.RaceCompleted();
        WriteRow(true, seconds);
    }

    void OnDestroy()
    {
        if (!active) return;
        if (raceManager != null) raceManager.RaceFinished -= OnRaceFinished;
        // A race that stopped before the finish: a restart, or the end of the game.
        WriteRow(false, 0f);
        StudySession.Save();
    }

    void WriteRow(bool completed, float seconds)
    {
        if (written) return;
        written = true;
        StudyLog.Write(StudyLog.RacesFile, StudyLog.RacesHeader,
            StudySession.ParticipantId, StudySession.VersionName, StudySession.Position,
            raceNumber, completed,
            completed ? (Mathf.Round(seconds * 100f) / 100f).ToString(System.Globalization.CultureInfo.InvariantCulture) : "",
            engine, wings, accessory,
            stats.topSpeed, stats.acceleration, stats.handling, stats.weight,
            raceManager != null ? raceManager.HitCount : 0,
            raceManager != null ? raceManager.BoostCount : 0,
            StudyLog.Now());
    }

    static string PartName(PartCatalog catalog, PartCategory category)
    {
        ShipPart part = ShipLoadout.GetPart(catalog, category);
        return part != null ? part.displayName : "";
    }
}
