using UnityEngine;

/// <summary>
/// One row of the ship builder page: a part category (e.g. Engine) with
/// previous/next buttons that cycle through the available parts.
/// </summary>
public class PartSelectorRow : MonoBehaviour
{
    public string[] options;
    public TMPro.TMP_Text valueLabel;
    public UnityEngine.UI.Button previousButton;
    public UnityEngine.UI.Button nextButton;

    int index;

    public int SelectedIndex => index;
    public string SelectedOption => options != null && options.Length > 0 ? options[index] : null;

    public event System.Action<PartSelectorRow> SelectionChanged;

    void Awake()
    {
        if (previousButton != null) previousButton.onClick.AddListener(() => Step(-1));
        if (nextButton != null) nextButton.onClick.AddListener(() => Step(1));
        Refresh();
    }

    /// <summary>Replaces the options of this row and selects one of them.</summary>
    public void SetOptions(string[] newOptions, int selectedIndex)
    {
        options = newOptions;
        index = options != null && options.Length > 0 ? Mathf.Clamp(selectedIndex, 0, options.Length - 1) : 0;
        Refresh();
    }

    void Step(int direction)
    {
        if (options == null || options.Length == 0) return;
        index = (index + direction + options.Length) % options.Length;
        Refresh();
        SelectionChanged?.Invoke(this);
    }

    void Refresh()
    {
        if (valueLabel != null) valueLabel.text = SelectedOption ?? "-";
    }
}
