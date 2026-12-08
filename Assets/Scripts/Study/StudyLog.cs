using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Writes the study data as CSV files. Each file gets its header line when
/// the first row is written. Each row is written to the disk immediately,
/// so a stop of the game does not lose data.
/// </summary>
public static class StudyLog
{
    public const string ParticipantsFile = "participants.csv";
    public const string VersionsFile = "versions.csv";
    public const string RacesFile = "races.csv";
    public const string AnswersFile = "answers.csv";

    public const string ParticipantsHeader = "participant_id,first_version,second_version,start_timestamp";
    public const string VersionsHeader = "participant_id,version,order_position,play_seconds,races_started,races_completed,race_restarts,build_menu_opens_after_first,build_menu_seconds,start_timestamp,end_timestamp";
    public const string RacesHeader = "participant_id,version,order_position,race_number,completed,race_seconds,engine,wings,accessory,top_speed,acceleration,handling,weight,hits,boosts,timestamp";
    public const string AnswersHeader = "participant_id,question_code,version,order_position,answer,timestamp";

    /// <summary>The folder of all study files.</summary>
    public static string Folder => Path.Combine(Application.persistentDataPath, "study");

    /// <summary>The time now, as ISO 8601 with the time zone.</summary>
    public static string Now() => DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");

    /// <summary>Adds one row to a file. Creates the folder and the file if necessary.</summary>
    public static void Write(string file, string header, params object[] values)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            string path = Path.Combine(Folder, file);
            var line = new StringBuilder();
            if (!File.Exists(path)) line.Append(header).Append('\n');
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0) line.Append(',');
                line.Append(Escape(values[i]));
            }
            line.Append('\n');
            File.AppendAllText(path, line.ToString(), new UTF8Encoding(false));
        }
        catch (Exception e)
        {
            Debug.LogError("The study log could not write to " + file + ": " + e.Message);
        }
    }

    /// <summary>Numbers use a point. Text with a comma, a quote, or a new line gets quotes.</summary>
    static string Escape(object value)
    {
        if (value == null) return "";
        string text = value is IFormattable number
            ? number.ToString(null, System.Globalization.CultureInfo.InvariantCulture)
            : value.ToString();
        if (value is bool) text = text.ToLowerInvariant();
        if (text.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0) return text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
