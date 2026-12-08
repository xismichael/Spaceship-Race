using System.Collections.Generic;

/// <summary>One question of the survey.</summary>
public class SurveyQuestion
{
    public enum Kind { Scale, Options, Text }

    public string code;
    public string text;
    public Kind kind;
    /// <summary>Scale: the labels of 1 and 7.</summary>
    public string lowLabel, highLabel;
    /// <summary>Options: the texts of the options.</summary>
    public string[] options;
    /// <summary>The participant must answer before the page can close.</summary>
    public bool required;

    public static SurveyQuestion Scale(string code, string text) => new SurveyQuestion
    {
        code = code, text = text, kind = Kind.Scale, required = true,
        lowLabel = "Strongly disagree", highLabel = "Strongly agree"
    };

    public static SurveyQuestion Choice(string code, string text, params string[] options) => new SurveyQuestion
    {
        code = code, text = text, kind = Kind.Options, required = true, options = options
    };

    public static SurveyQuestion FreeText(string code, string text) => new SurveyQuestion
    {
        code = code, text = text, kind = Kind.Text, required = false
    };
}

/// <summary>
/// All texts of the study, in one place. The texts never contain the names
/// of the two versions.
/// </summary>
public static class SurveyQuestions
{
    public const int ScaleSteps = 7;

    public const string Instruction =
        "Build your ship and race. You can race again or change your ship as often as you like. When you are done with this version, press Finish.";
    public const string NextNotice = "Next, you will play a different version.";
    public const string ThankYou = "Thank you for your participation!";

    public const string FirstVersion = "The first version";
    public const string SecondVersion = "The second version";
    public const string NoPreference = "No preference";

    public static readonly List<SurveyQuestion> Background = new List<SurveyQuestion>
    {
        SurveyQuestion.Choice("B1", "How often do you play racing games?",
            "Never", "Less than once a month", "Monthly", "Weekly", "Daily")
    };

    public static readonly List<SurveyQuestion> PerVersion = new List<SurveyQuestion>
    {
        SurveyQuestion.Scale("C1", "Before my last race, I was confident in the choices I made for my ship."),
        SurveyQuestion.Scale("A1", "I feel attached to my final ship."),
        SurveyQuestion.Scale("S1", "I am satisfied with how my final ship performed."),
        SurveyQuestion.Scale("S2", "I am satisfied with how my final ship looks."),
        SurveyQuestion.Scale("M1", "I was able to make choices freely when I built my ship."),
        SurveyQuestion.Scale("R1", "I would like to play this version again.")
    };

    public static readonly List<SurveyQuestion> Final = new List<SurveyQuestion>
    {
        SurveyQuestion.Choice("F1", "Which version did you prefer?", FirstVersion, SecondVersion, NoPreference),
        SurveyQuestion.FreeText("F2", "Why?"),
        SurveyQuestion.FreeText("F3", "Was anything in the game or the questions unclear?")
    };
}
