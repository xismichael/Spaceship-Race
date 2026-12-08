using System;
using UnityEngine;

/// <summary>The steps of one study session, in their order.</summary>
public enum StudyStep { None, Background, Instruction, Playing, VersionSurvey, NextNotice, FinalSurvey, ThankYou }

/// <summary>
/// The state of the study session of one participant: the ID, the order of
/// the two versions, the current step, and the counts of the current
/// version. The state is saved after each change, so a session continues
/// after a stop of the game.
///
/// "Linked" is the Parts stats mode. "Separate" is the Points stats mode.
/// The participant never sees these two words.
/// </summary>
public static class StudySession
{
    [Serializable]
    class Data
    {
        public int id;
        public int firstVersion;
        public int position = 1;
        public int step;
        public float playSeconds;
        public float buildSeconds;
        public int racesStarted;
        public int racesCompleted;
        public int restarts;
        public int buildOpensAfterFirst;
        public bool firstBuildDone;
        public float bestSeconds;
        public string versionStart = "";
    }

    const string DataKey = "Study_Session";
    const string EnabledKey = "Study_Enabled";
    const string NextIdKey = "Study_NextId";

    static Data data;

    static Data D
    {
        get
        {
            if (data == null)
            {
                data = new Data();
                string saved = PlayerPrefs.GetString(DataKey, "");
                if (saved != "") JsonUtility.FromJsonOverwrite(saved, data);
            }
            return data;
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetString(DataKey, JsonUtility.ToJson(D));
        PlayerPrefs.Save();
    }

    /// <summary>The study switch. The builder scene sets it. When off, the game has no study parts.</summary>
    public static bool Enabled
    {
        get => PlayerPrefs.GetInt(EnabledKey, 0) == 1;
        set { PlayerPrefs.SetInt(EnabledKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static StudyStep Step
    {
        get => (StudyStep)D.step;
        set { D.step = (int)value; Save(); }
    }

    /// <summary>True while the participant builds and races in a version.</summary>
    public static bool Playing => Enabled && Step == StudyStep.Playing;

    /// <summary>The ID that the next new participant gets.</summary>
    public static int NextId => PlayerPrefs.GetInt(NextIdKey, 1);

    public static string IdText(int id) => "P" + id.ToString("000");
    public static string ParticipantId => IdText(D.id);

    /// <summary>1 for the first version of this participant, 2 for the second version.</summary>
    public static int Position => D.position;

    /// <summary>The stats mode of the current version.</summary>
    public static StatsMode Version => VersionAt(D.position);

    public static StatsMode VersionAt(int position)
    {
        var first = (StatsMode)D.firstVersion;
        if (position == 1) return first;
        return first == StatsMode.Parts ? StatsMode.Points : StatsMode.Parts;
    }

    /// <summary>The name of a version in the data files. Do not show it to the participant.</summary>
    public static string NameOf(StatsMode mode) => mode == StatsMode.Parts ? "Linked" : "Separate";
    public static string VersionName => NameOf(Version);

    public static int RacesStarted => D.racesStarted;
    public static int RacesCompleted => D.racesCompleted;

    /// <summary>
    /// Starts the session of a new participant. The two orders alternate:
    /// an odd ID gets Linked first, an even ID gets Separate first.
    /// </summary>
    public static void Begin()
    {
        data = new Data { id = NextId };
        PlayerPrefs.SetInt(NextIdKey, data.id + 1);
        data.firstVersion = (int)(data.id % 2 == 1 ? StatsMode.Parts : StatsMode.Points);
        data.step = (int)StudyStep.Background;
        Save();
        StudyLog.Write(StudyLog.ParticipantsFile, StudyLog.ParticipantsHeader,
            ParticipantId, NameOf(VersionAt(1)), NameOf(VersionAt(2)), StudyLog.Now());
    }

    /// <summary>Stops the session with no more data. The next participant gets a new ID.</summary>
    public static void Abandon()
    {
        data = new Data();
        Save();
    }

    /// <summary>
    /// Starts the play of a version: the counts go to zero, the ship goes to
    /// the default parts with no assigned points, and the best time is empty.
    /// </summary>
    public static void BeginVersion(int position)
    {
        D.position = position;
        D.playSeconds = D.buildSeconds = 0f;
        D.racesStarted = D.racesCompleted = D.restarts = D.buildOpensAfterFirst = 0;
        D.firstBuildDone = false;
        D.bestSeconds = 0f;
        D.versionStart = StudyLog.Now();
        D.step = (int)StudyStep.Playing;

        foreach (PartCategory category in Enum.GetValues(typeof(PartCategory))) ShipLoadout.SetIndex(category, 0);
        CustomStats.Reset();
        StatsModeSetting.Current = Version;
        Save();
    }

    /// <summary>Adds play time. Call it each frame while the participant plays, in each scene.</summary>
    public static void AddPlayTime(float seconds, bool inBuildMenu)
    {
        D.playSeconds += seconds;
        if (inBuildMenu) D.buildSeconds += seconds;
    }

    /// <summary>Call it when the build menu opens. The first time is the first build and does not count.</summary>
    public static void BuildMenuOpened()
    {
        if (D.firstBuildDone) D.buildOpensAfterFirst++;
        Save();
    }

    /// <summary>Call it when a race starts. Returns the number of the race in this version.</summary>
    public static int RaceStarted()
    {
        D.firstBuildDone = true;
        D.racesStarted++;
        Save();
        return D.racesStarted;
    }

    public static void RaceCompleted()
    {
        D.racesCompleted++;
        Save();
    }

    /// <summary>A restart of a race before the finish.</summary>
    public static void RaceRestarted()
    {
        D.restarts++;
        Save();
    }

    /// <summary>The best race time of this participant in this version, or 0 with no completed race.</summary>
    public static float BestSeconds => D.bestSeconds;

    /// <summary>Records a race time. Returns true if it is better than an older time of this version.</summary>
    public static bool SubmitTime(float seconds)
    {
        bool hadBest = D.bestSeconds > 0f;
        if (hadBest && seconds >= D.bestSeconds) return false;
        D.bestSeconds = seconds;
        Save();
        return hadBest;
    }

    /// <summary>Ends the play of the current version and writes its row.</summary>
    public static void FinishVersion()
    {
        StudyLog.Write(StudyLog.VersionsFile, StudyLog.VersionsHeader,
            ParticipantId, VersionName, D.position,
            Mathf.Round(D.playSeconds * 10f) / 10f,
            D.racesStarted, D.racesCompleted, D.restarts, D.buildOpensAfterFirst,
            Mathf.Round(D.buildSeconds * 10f) / 10f,
            D.versionStart, StudyLog.Now());
        Step = StudyStep.VersionSurvey;
    }

    /// <summary>Writes one answer. With 'forVersion', the row has the current version and its position.</summary>
    public static void WriteAnswer(string code, string answer, string timestamp, bool forVersion)
    {
        StudyLog.Write(StudyLog.AnswersFile, StudyLog.AnswersHeader,
            ParticipantId, code,
            forVersion ? VersionName : "",
            forVersion ? D.position.ToString() : "",
            // One answer stays on one line of the file.
            (answer ?? "").Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' '), timestamp);
    }
}
