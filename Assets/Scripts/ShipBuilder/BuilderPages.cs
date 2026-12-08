using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The two pages of the ship builder: Parts and Points. The open page sets
/// the stats mode. The part selection stays the same on the two pages.
/// </summary>
public class BuilderPages : MonoBehaviour
{
    [Header("Parts page")]
    public GameObject partsPage;
    public Button partsTab;
    public ShipBuilder partsBuilder;

    [Header("Points page")]
    public GameObject pointsPage;
    public Button pointsTab;
    public PointsPage points;

    [Header("Tab colours")]
    public Color selectedColor = Color.white;
    public Color notSelectedColor = new Color(1f, 1f, 1f, 0.35f);

    void Start()
    {
        bool study = StudySession.Playing;
        if (!study)
        {
            if (partsTab != null) partsTab.onClick.AddListener(() => Show(StatsMode.Parts));
            if (pointsTab != null) pointsTab.onClick.AddListener(() => Show(StatsMode.Points));
        }

        // A ship from points cannot have a larger stat than the best ship from parts.
        if (partsBuilder != null && partsBuilder.catalog != null)
        {
            ShipStats largest = partsBuilder.catalog.LargestPossible();
            float top = 0f;
            for (int i = 0; i < ShipStats.Count; i++) top = Mathf.Max(top, largest.Get(i));
            CustomStats.MaxPerStat = Mathf.Max(0, Mathf.FloorToInt(top - ShipStats.Base));
            CustomStats.ApplyLimit();
        }

        if (study) StartStudyVersion();
        else Show(StatsModeSetting.Current);
    }

    /// <summary>
    /// A study session: the participant cannot change the version.
    /// Linked: only the parts page, with no tabs.
    /// Separate: the stats always come from the points. The two tabs only
    /// change the page: the parts for the look, and the points for the stats.
    /// </summary>
    void StartStudyVersion()
    {
        if (StudySession.Version == StatsMode.Parts)
        {
            if (partsTab != null) partsTab.gameObject.SetActive(false);
            if (pointsTab != null) pointsTab.gameObject.SetActive(false);
            Show(StatsMode.Parts);
            return;
        }

        SetTab(partsTab, "Look", () => ShowPage(true));
        SetTab(pointsTab, "Stats", () => ShowPage(false));

        // The number of unused points stays visible on the two pages, because it controls the start button.
        if (points != null && points.pointsLeftLabel != null && pointsPage != null)
            points.pointsLeftLabel.transform.SetParent(pointsPage.transform.parent, true);

        Show(StatsMode.Points);
        ShowPage(true);
    }

    static void SetTab(Button tab, string text, UnityEngine.Events.UnityAction onClick)
    {
        if (tab == null) return;
        var label = tab.GetComponentInChildren<TMPro.TMP_Text>();
        if (label != null) label.text = text;
        tab.onClick.AddListener(onClick);
    }

    /// <summary>Opens one page. The source of the stats does not change.</summary>
    void ShowPage(bool parts)
    {
        if (partsPage != null) partsPage.SetActive(parts);
        if (pointsPage != null) pointsPage.SetActive(!parts);
        if (partsTab != null) partsTab.image.color = parts ? selectedColor : notSelectedColor;
        if (pointsTab != null) pointsTab.image.color = parts ? notSelectedColor : selectedColor;
    }

    /// <summary>Opens one page and makes it the source of the stats.</summary>
    public void Show(StatsMode mode)
    {
        StatsModeSetting.Current = mode;
        bool parts = mode == StatsMode.Parts;

        if (partsPage != null) partsPage.SetActive(parts);
        if (pointsPage != null) pointsPage.SetActive(!parts);
        if (partsTab != null) partsTab.image.color = parts ? selectedColor : notSelectedColor;
        if (pointsTab != null) pointsTab.image.color = parts ? notSelectedColor : selectedColor;

        // Stop the old source first, so that the new source writes the stats last.
        if (parts)
        {
            if (points != null) points.SetStatsActive(false);
            if (partsBuilder != null) partsBuilder.SetStatsActive(true);
        }
        else
        {
            if (partsBuilder != null) partsBuilder.SetStatsActive(false);
            if (points != null) points.SetStatsActive(true);
        }
    }
}
