using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the study session in the builder scene: the start screen, the
/// questions, the instruction, and the change to the next version. During
/// the play of a version it shows nothing and counts the time in the build
/// menu. With 'studyMode' off, the game has no study parts.
/// </summary>
public class StudyFlow : MonoBehaviour
{
    [Tooltip("On: the game runs study sessions. Off: the game is the normal game.")]
    public bool studyMode = true;
    public SurveyPanel panel;

    void Awake()
    {
        // Awake runs before the Start of the builder pages, which read the switch.
        StudySession.Enabled = studyMode;
        if (studyMode && StudySession.Step == StudyStep.ThankYou) StudySession.Step = StudyStep.None;
    }

    void Start()
    {
        if (!studyMode || panel == null) return;
        if (StudySession.Step == StudyStep.Playing) StudySession.BuildMenuOpened();
        Show();
    }

    void Update()
    {
        if (!studyMode) return;
        if (StudySession.Step == StudyStep.Playing) StudySession.AddPlayTime(Time.unscaledDeltaTime, true);

        // For the researcher: Shift + F10 stops the session of this participant.
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.shiftKey.isPressed && keyboard.f10Key.wasPressedThisFrame
            && StudySession.Step != StudyStep.None)
        {
            StudySession.Abandon();
            Reload();
        }
    }

    void OnDestroy()
    {
        if (studyMode) StudySession.Save();
    }

    /// <summary>Shows the screen of the current step.</summary>
    void Show()
    {
        switch (StudySession.Step)
        {
            case StudyStep.None:
                panel.ShowMessage("Participant " + StudySession.IdText(StudySession.NextId), null,
                    "Start session", () => { StudySession.Begin(); Show(); },
                    "Open data folder", OpenDataFolder);
                break;

            case StudyStep.Background:
                panel.ShowQuestions(SurveyQuestions.Background, answers =>
                {
                    WriteAnswers(answers, false);
                    StudySession.Step = StudyStep.Instruction;
                    Show();
                });
                break;

            case StudyStep.Instruction:
                panel.ShowMessage(null, SurveyQuestions.Instruction, "Start", () =>
                {
                    // The build menu reads the reset ship and the version when the scene loads again.
                    StudySession.BeginVersion(StudySession.Position);
                    Reload();
                });
                break;

            case StudyStep.Playing:
                panel.Hide();
                break;

            case StudyStep.VersionSurvey:
                panel.ShowQuestions(SurveyQuestions.PerVersion, answers =>
                {
                    WriteAnswers(answers, true);
                    StudySession.Step = StudySession.Position == 1 ? StudyStep.NextNotice : StudyStep.FinalSurvey;
                    Show();
                });
                break;

            case StudyStep.NextNotice:
                panel.ShowMessage(null, SurveyQuestions.NextNotice, "Continue", () =>
                {
                    StudySession.BeginVersion(2);
                    StudySession.Step = StudyStep.Instruction;
                    Show();
                });
                break;

            case StudyStep.FinalSurvey:
                panel.ShowQuestions(SurveyQuestions.Final, answers =>
                {
                    WriteAnswers(answers, false);
                    StudySession.Step = StudyStep.ThankYou;
                    Show();
                });
                break;

            case StudyStep.ThankYou:
                panel.ShowMessage(SurveyQuestions.ThankYou, null, null, null);
                break;
        }
    }

    static void WriteAnswers(List<SurveyPanel.Answer> answers, bool forVersion)
    {
        foreach (SurveyPanel.Answer answer in answers)
        {
            string value = answer.value ?? "";

            // The data shows which version the participant prefers, not only its position.
            if (answer.code == "F1")
            {
                value = answer.optionIndex == 0 ? "First" : answer.optionIndex == 1 ? "Second" : "None";
                StudySession.WriteAnswer(answer.code, value, answer.timestamp, forVersion);
                string version = answer.optionIndex == 0 ? StudySession.NameOf(StudySession.VersionAt(1))
                    : answer.optionIndex == 1 ? StudySession.NameOf(StudySession.VersionAt(2)) : "None";
                StudySession.WriteAnswer("F1_version", version, answer.timestamp, forVersion);
                continue;
            }
            StudySession.WriteAnswer(answer.code, value, answer.timestamp, forVersion);
        }
    }

    static void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    static void OpenDataFolder()
    {
        System.IO.Directory.CreateDirectory(StudyLog.Folder);
#if UNITY_EDITOR
        UnityEditor.EditorUtility.RevealInFinder(StudyLog.Folder);
#else
        Application.OpenURL("file://" + StudyLog.Folder);
#endif
    }
}
