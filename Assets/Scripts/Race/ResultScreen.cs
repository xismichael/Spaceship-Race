using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Shows the result panel after the finish: the time, the best time, and the
/// buttons for a new race and for the ship builder.
/// </summary>
public class ResultScreen : MonoBehaviour
{
    [Header("Scene objects")]
    public RaceManager raceManager;
    public CourseBuilder course;

    [Header("Panel")]
    [Tooltip("The panel is off until the race ends.")]
    public GameObject panel;
    public TMPro.TMP_Text timeText;
    public TMPro.TMP_Text bestText;
    public GameObject newBestBadge;
    public TMPro.TMP_Text statsText;
    public Button retryButton;
    public Button builderButton;
    [Tooltip("Study sessions only: ends the current version. Off in the normal game.")]
    public Button finishButton;

    [Header("Behaviour")]
    [Tooltip("Seconds between the finish and the panel.")]
    public float delaySeconds = 1.2f;
    [Tooltip("Name of the ship builder scene.")]
    public string builderScene = "SampleScene";

    int CourseSeed => course != null ? course.seed : 0;

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (retryButton != null) retryButton.onClick.AddListener(Retry);
        if (builderButton != null) builderButton.onClick.AddListener(BackToBuilder);
        if (finishButton != null) finishButton.onClick.AddListener(FinishVersion);
        ArrangeButtons(StudySession.Playing);
    }

    /// <summary>
    /// The normal game has two buttons. A study session has three buttons in
    /// one row, with the texts of the study.
    /// </summary>
    void ArrangeButtons(bool study)
    {
        if (finishButton != null) finishButton.gameObject.SetActive(study);
        if (!study || retryButton == null || builderButton == null || finishButton == null) return;

        Button[] buttons = { retryButton, builderButton, finishButton };
        string[] texts = { "Race again", "Edit ship", "Finish this version" };
        for (int i = 0; i < buttons.Length; i++)
        {
            var rect = (RectTransform)buttons[i].transform;
            rect.sizeDelta = new Vector2(244f, rect.sizeDelta.y);
            rect.anchoredPosition = new Vector2((i - 1) * 256f, rect.anchoredPosition.y);
            var label = buttons[i].GetComponentInChildren<TMPro.TMP_Text>();
            if (label == null) continue;
            label.rectTransform.sizeDelta = new Vector2(228f, label.rectTransform.sizeDelta.y);
            label.text = texts[i];
            label.enableAutoSizing = true;
            label.fontSizeMax = 30f;
            label.fontSizeMin = 18f;
        }
    }

    void OnEnable()
    {
        if (raceManager != null) raceManager.RaceFinished += OnRaceFinished;
    }

    void OnDisable()
    {
        if (raceManager != null) raceManager.RaceFinished -= OnRaceFinished;
    }

    void Update()
    {
        // A quick restart at any moment: R on the keyboard, or the top face button on a gamepad.
        bool restart = (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame);
        if (restart) Retry();
    }

    void OnRaceFinished(float seconds)
    {
        // Compare with the old best time before the new time replaces it.
        // In a study session, the best time is that of this participant in this version only.
        bool study = StudySession.Playing;
        bool hadBest = study ? false : BestTime.Has(CourseSeed);
        bool isNewBest = study ? StudySession.SubmitTime(seconds) : BestTime.Submit(CourseSeed, seconds);
        if (study) hadBest = isNewBest;
        float best = study ? StudySession.BestSeconds : BestTime.Get(CourseSeed);

        if (timeText != null) timeText.text = RaceManager.FormatTime(seconds);
        if (bestText != null) bestText.text = "Best  " + RaceManager.FormatTime(best);
        if (newBestBadge != null) newBestBadge.SetActive(isNewBest && hadBest);
        if (statsText != null)
            statsText.text = "Hits  " + raceManager.HitCount + "      Boosts  " + raceManager.BoostCount;

        StartCoroutine(ShowAfterDelay());
    }

    IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);
        if (raceManager != null && raceManager.messageText != null) raceManager.messageText.text = "";
        if (panel != null) panel.SetActive(true);

        // Select a button, so a gamepad or the keyboard can use the panel.
        if (retryButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
    }

    public void Retry()
    {
        // A study session counts each restart of a race before the finish.
        if (StudySession.Playing && raceManager != null && raceManager.State != RaceManager.RaceState.Finished)
            StudySession.RaceRestarted();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToBuilder()
    {
        SceneManager.LoadScene(builderScene);
    }

    /// <summary>Study sessions only: ends the current version and opens its questions.</summary>
    public void FinishVersion()
    {
        StudySession.FinishVersion();
        SceneManager.LoadScene(builderScene);
    }

    [ContextMenu("Reset best time")]
    void ResetBestTime()
    {
        BestTime.Reset(CourseSeed);
        Debug.Log("The best time for course seed " + CourseSeed + " is removed.");
    }
}
