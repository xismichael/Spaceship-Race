using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The full-screen panel of the study: a message with buttons, or one page
/// of questions. The panel builds its own canvas and controls, so the
/// scenes need no survey objects. It knows nothing about the session.
/// </summary>
public class SurveyPanel : MonoBehaviour
{
    /// <summary>One answer of a page.</summary>
    public struct Answer
    {
        public string code;
        public string value;
        /// <summary>For an option question: the position of the option, from 0. Else -1.</summary>
        public int optionIndex;
        public string timestamp;
    }

    public TMP_FontAsset font;
    [Tooltip("The round shape of the buttons. Optional.")]
    public Sprite buttonSprite;

    static readonly Color Background = new Color32(0x0D, 0x12, 0x21, 0xFF);
    static readonly Color Card = new Color32(0x1C, 0x26, 0x40, 0xFF);
    static readonly Color Light = new Color32(0xF5, 0xF5, 0xF5, 0xFF);
    static readonly Color Selected = new Color32(0xFF, 0xD2, 0x4D, 0xFF);
    static readonly Color Dark = new Color32(0x1C, 0x26, 0x40, 0xFF);
    static readonly Color Soft = new Color32(0xB8, 0xC2, 0xE0, 0xFF);

    const float PageWidth = 1500f;

    RectTransform root;
    RectTransform page;

    void Build()
    {
        if (root != null) return;
        var canvasObject = new GameObject("StudyCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // The background covers the game and stops the clicks to it.
        root = Rect("Background", canvasObject.transform);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = root.offsetMax = Vector2.zero;
        root.gameObject.AddComponent<Image>().color = Background;
    }

    /// <summary>Removes the old page and makes an empty page in the centre of the screen.</summary>
    void NewPage()
    {
        Build();
        root.gameObject.SetActive(true);
        if (page != null) Destroy(page.gameObject);
        page = Rect("Page", root);
        page.sizeDelta = new Vector2(PageWidth, 1000f);
    }

    public void Hide()
    {
        if (root != null) root.gameObject.SetActive(false);
    }

    /// <summary>Shows a text with one button, or with two buttons.</summary>
    public void ShowMessage(string title, string body, string buttonLabel, Action onButton,
        string secondLabel = null, Action onSecond = null)
    {
        NewPage();
        float y = 220f;
        if (!string.IsNullOrEmpty(title))
        {
            Label(title, 64f, Light, TextAlignmentOptions.Center, new Vector2(0f, y), new Vector2(PageWidth, 90f));
            y -= 130f;
        }
        if (!string.IsNullOrEmpty(body))
        {
            Label(body, 40f, Light, TextAlignmentOptions.Center, new Vector2(0f, y - 60f), new Vector2(1200f, 240f));
            y -= 300f;
        }
        if (buttonLabel == null) return;

        bool two = secondLabel != null;
        Button first = MakeButton(buttonLabel, 40f, new Vector2(two ? -230f : 0f, y), new Vector2(420f, 100f));
        first.onClick.AddListener(() => onButton?.Invoke());
        if (two)
        {
            Button second = MakeButton(secondLabel, 40f, new Vector2(230f, y), new Vector2(420f, 100f));
            second.onClick.AddListener(() => onSecond?.Invoke());
        }
    }

    /// <summary>
    /// Shows one page of questions. The Next button is off until each
    /// required question has an answer. Then 'onDone' gets all answers.
    /// </summary>
    public void ShowQuestions(List<SurveyQuestion> questions, Action<List<Answer>> onDone)
    {
        NewPage();
        var answers = new Answer[questions.Count];
        var inputs = new TMP_InputField[questions.Count];
        Button next = null;

        void Refresh()
        {
            bool complete = true;
            for (int i = 0; i < questions.Count; i++)
                if (questions[i].required && answers[i].value == null) complete = false;
            if (next != null) next.interactable = complete;
        }

        // The height of each question, to put the page in the centre.
        float total = 0f;
        foreach (SurveyQuestion question in questions) total += Height(question);
        float y = Mathf.Min(480f, (total + 130f) * 0.5f);

        for (int i = 0; i < questions.Count; i++)
        {
            int index = i;
            SurveyQuestion question = questions[i];
            answers[i] = new Answer { code = question.code, value = null, optionIndex = -1 };

            Label(question.text, 34f, Light, TextAlignmentOptions.Left, new Vector2(0f, y - 26f), new Vector2(PageWidth, 52f));

            if (question.kind == SurveyQuestion.Kind.Scale)
            {
                const float size = 62f, step = 84f;
                float rowY = y - 92f;
                float half = step * (SurveyQuestions.ScaleSteps - 1) * 0.5f;
                Label(question.lowLabel, 26f, Soft, TextAlignmentOptions.Right, new Vector2(-half - 60f - 180f, rowY), new Vector2(360f, 50f));
                Label(question.highLabel, 26f, Soft, TextAlignmentOptions.Left, new Vector2(half + 60f + 180f, rowY), new Vector2(360f, 50f));

                var buttons = new Button[SurveyQuestions.ScaleSteps];
                for (int value = 1; value <= SurveyQuestions.ScaleSteps; value++)
                {
                    int chosen = value;
                    Button button = MakeButton(value.ToString(), 30f, new Vector2(-half + step * (value - 1), rowY), new Vector2(size, size));
                    buttons[value - 1] = button;
                    button.onClick.AddListener(() =>
                    {
                        answers[index].value = chosen.ToString();
                        answers[index].timestamp = StudyLog.Now();
                        for (int b = 0; b < buttons.Length; b++) buttons[b].image.color = b == chosen - 1 ? Selected : Light;
                        Refresh();
                    });
                }
            }
            else if (question.kind == SurveyQuestion.Kind.Options)
            {
                int count = question.options.Length;
                float width = Mathf.Min(420f, (PageWidth - 20f * (count - 1)) / count);
                float step = width + 20f;
                float rowY = y - 105f;
                var buttons = new Button[count];
                for (int option = 0; option < count; option++)
                {
                    int chosen = option;
                    Button button = MakeButton(question.options[option], 28f, new Vector2(-step * (count - 1) * 0.5f + step * option, rowY), new Vector2(width, 84f));
                    buttons[option] = button;
                    button.onClick.AddListener(() =>
                    {
                        answers[index].value = question.options[chosen];
                        answers[index].optionIndex = chosen;
                        answers[index].timestamp = StudyLog.Now();
                        for (int b = 0; b < buttons.Length; b++) buttons[b].image.color = b == chosen ? Selected : Light;
                        Refresh();
                    });
                }
            }
            else
            {
                inputs[i] = MakeTextField(new Vector2(0f, y - 135f), new Vector2(PageWidth, 150f));
            }

            y -= Height(question);
        }

        next = MakeButton("Next", 40f, new Vector2(0f, y - 60f), new Vector2(360f, 96f));
        next.onClick.AddListener(() =>
        {
            for (int i = 0; i < questions.Count; i++)
            {
                if (inputs[i] == null) continue;
                answers[i].value = inputs[i].text ?? "";
                answers[i].timestamp = StudyLog.Now();
            }
            onDone?.Invoke(new List<Answer>(answers));
        });
        Refresh();
    }

    static float Height(SurveyQuestion question)
    {
        switch (question.kind)
        {
            case SurveyQuestion.Kind.Scale: return 142f;
            case SurveyQuestion.Kind.Options: return 180f;
            default: return 235f;
        }
    }

    // ---- Controls ----

    static RectTransform Rect(string name, Transform parent)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    TMP_Text Label(string text, float size, Color color, TextAlignmentOptions alignment, Vector2 position, Vector2 box, Transform parent = null)
    {
        RectTransform rect = Rect("Label", parent != null ? parent : page);
        rect.anchoredPosition = position;
        rect.sizeDelta = box;
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        // A long text becomes smaller, so it stays in its box.
        label.enableAutoSizing = true;
        label.fontSizeMax = size;
        label.fontSizeMin = size * 0.5f;
        return label;
    }

    Button MakeButton(string text, float fontSize, Vector2 position, Vector2 size)
    {
        RectTransform rect = Rect("Button", page);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var image = rect.gameObject.AddComponent<Image>();
        image.color = Light;
        if (buttonSprite != null)
        {
            image.sprite = buttonSprite;
            image.type = buttonSprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            // Make the round ends fit the height of the button.
            float border = buttonSprite.border.x + buttonSprite.border.z;
            if (border > 0f) image.pixelsPerUnitMultiplier = Mathf.Max(1f, border / Mathf.Min(size.x, size.y));
        }
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        Label(text, fontSize, Dark, TextAlignmentOptions.Center, Vector2.zero, size - new Vector2(24f, 10f), rect);
        return button;
    }

    TMP_InputField MakeTextField(Vector2 position, Vector2 size)
    {
        GameObject fieldObject = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        var rect = fieldObject.GetComponent<RectTransform>();
        rect.SetParent(page, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        fieldObject.GetComponent<Image>().color = Light;

        var field = fieldObject.GetComponent<TMP_InputField>();
        field.lineType = TMP_InputField.LineType.MultiLineNewline;
        field.characterLimit = 1000;
        foreach (TMP_Text text in fieldObject.GetComponentsInChildren<TMP_Text>(true))
        {
            if (font != null) text.font = font;
            text.fontSize = 28f;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.color = text == field.placeholder ? new Color(Dark.r, Dark.g, Dark.b, 0.45f) : Dark;
        }
        if (field.placeholder is TMP_Text placeholder) placeholder.text = "Type your answer here (optional)";
        return field;
    }
}
