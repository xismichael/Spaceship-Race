using UnityEngine;

/// <summary>
/// Saves and reads the best race time with PlayerPrefs. Each course seed has
/// its own best time, because a different seed gives a different course.
/// </summary>
public static class BestTime
{
    static string Key(int courseSeed) => "BestTime_" + courseSeed;

    /// <summary>True if a best time is saved for this course.</summary>
    public static bool Has(int courseSeed) => PlayerPrefs.HasKey(Key(courseSeed));

    /// <summary>The best time in seconds. Call Has first.</summary>
    public static float Get(int courseSeed) => PlayerPrefs.GetFloat(Key(courseSeed));

    /// <summary>Saves the time if it is better than the saved time. Returns true if it was saved.</summary>
    public static bool Submit(int courseSeed, float seconds)
    {
        if (Has(courseSeed) && seconds >= Get(courseSeed)) return false;
        PlayerPrefs.SetFloat(Key(courseSeed), seconds);
        PlayerPrefs.Save();
        return true;
    }

    public static void Reset(int courseSeed)
    {
        PlayerPrefs.DeleteKey(Key(courseSeed));
        PlayerPrefs.Save();
    }
}
