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
        if (partsTab != null) partsTab.onClick.AddListener(() => Show(StatsMode.Parts));
        if (pointsTab != null) pointsTab.onClick.AddListener(() => Show(StatsMode.Points));

        // A ship from points cannot have a larger stat than the best ship from parts.
        if (partsBuilder != null && partsBuilder.catalog != null)
        {
            ShipStats largest = partsBuilder.catalog.LargestPossible();
            float top = 0f;
            for (int i = 0; i < ShipStats.Count; i++) top = Mathf.Max(top, largest.Get(i));
            CustomStats.MaxPerStat = Mathf.Max(0, Mathf.FloorToInt(top - ShipStats.Base));
            CustomStats.ApplyLimit();
        }

        Show(StatsModeSetting.Current);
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
