using UnityEngine;

/// <summary>
/// The Points page. The player divides a fixed number of points between the
/// stats. This page knows nothing about the parts.
/// </summary>
public class PointsPage : MonoBehaviour
{
    [Tooltip("One row for each stat, in this order: Top Speed, Acceleration, Handling, Weight.")]
    public StatPointRow[] rows;
    public TMPro.TMP_Text pointsLeftLabel;

    [Header("Stat display")]
    [Tooltip("The stat rows, in the same order as the rows above.")]
    public StatPips[] statPips;
    public Color baseColor = new Color(0.96f, 0.96f, 0.96f, 1f);
    [Tooltip("The colour of the points that the player assigned.")]
    public Color pointsColor = new Color(1f, 0.82f, 0.3f, 1f);

    bool connected;
    bool statsActive;

    /// <summary>Connects the buttons. It is safe to call it more than one time.</summary>
    void Connect()
    {
        if (connected || rows == null) return;
        connected = true;
        for (int i = 0; i < rows.Length; i++)
        {
            int stat = i;
            if (rows[i] == null) continue;
            if (rows[i].minusButton != null) rows[i].minusButton.onClick.AddListener(() => Change(stat, -1));
            if (rows[i].plusButton != null) rows[i].plusButton.onClick.AddListener(() => Change(stat, 1));
        }
    }

    /// <summary>
    /// Tells this page if it controls the stats. When it does, it shows the
    /// stats and saves them for the race.
    /// </summary>
    public void SetStatsActive(bool active)
    {
        Connect();
        statsActive = active;
        Refresh();
    }

    void Change(int stat, int amount)
    {
        if (CustomStats.Change(stat, amount)) Refresh();
    }

    void Refresh()
    {
        if (rows != null)
        {
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i] == null) continue;
                if (rows[i].valueLabel != null) rows[i].valueLabel.text = CustomStats.Get(i).ToString();
                if (rows[i].minusButton != null) rows[i].minusButton.interactable = CustomStats.CanChange(i, -1);
                if (rows[i].plusButton != null) rows[i].plusButton.interactable = CustomStats.CanChange(i, 1);
            }
        }
        if (pointsLeftLabel != null) pointsLeftLabel.text = "Points left: " + CustomStats.Left;

        if (!statsActive) return;

        if (statPips != null)
        {
            // The row must be long enough for all points in one stat.
            int length = Mathf.CeilToInt(ShipStats.Base) + CustomStats.Budget;
            var colors = new[] { baseColor, pointsColor };
            var amounts = new float[2];
            for (int i = 0; i < statPips.Length && i < ShipStats.Count; i++)
            {
                if (statPips[i] == null) continue;
                amounts[0] = ShipStats.Base;
                amounts[1] = CustomStats.Get(i);
                statPips[i].SetLength(length);
                statPips[i].Show(amounts, colors);
            }
        }
        ActiveShipStats.Current = CustomStats.Stats;
    }
}
