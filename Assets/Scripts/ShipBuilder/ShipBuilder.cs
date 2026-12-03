using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The ship builder page. It connects the part rows to the part catalog,
/// shows the stats of the selected parts, and starts the race.
/// </summary>
public class ShipBuilder : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public PartCategory category;
        public PartSelectorRow row;
        [Tooltip("The colour of the points that this category gives, in the stat display.")]
        public Color color = Color.white;
    }

    public PartCatalog catalog;
    [Tooltip("One row for each part category.")]
    public Slot[] slots;

    [Header("Stat display")]
    public StatPips topSpeedPips;
    public StatPips accelerationPips;
    public StatPips handlingPips;
    public StatPips weightPips;
    [Tooltip("The colour of the points that a ship with no parts has.")]
    public Color baseColor = new Color(0.96f, 0.96f, 0.96f, 1f);

    [Header("Ship preview")]
    [Tooltip("The 3D ship on the page. It shows the models of the selected parts.")]
    public ShipAssembler preview;

    [Header("Race")]
    public Button startButton;
    public string raceScene = "Race";

    bool ready;
    bool statsActive = true;

    readonly Dictionary<PartSelectorRow, List<ShipPart>> partsOfRow = new Dictionary<PartSelectorRow, List<ShipPart>>();

    void Start()
    {
        if (catalog != null && slots != null)
        {
            foreach (Slot slot in slots)
            {
                if (slot == null || slot.row == null) continue;
                List<ShipPart> parts = catalog.GetParts(slot.category);
                partsOfRow[slot.row] = parts;

                var names = new string[parts.Count];
                for (int i = 0; i < parts.Count; i++) names[i] = parts[i].displayName;

                // Start with the part that the player selected the last time.
                slot.row.SetOptions(names, ShipLoadout.GetIndex(slot.category));
                slot.row.SelectionChanged += OnSelectionChanged;
            }
        }

        if (startButton != null) startButton.onClick.AddListener(StartRace);
        ready = true;
        Refresh();
    }

    void OnSelectionChanged(PartSelectorRow row) => Refresh();

    /// <summary>
    /// Tells the builder if the parts control the stats. When they do not,
    /// the builder still saves the selection and shows the models.
    /// </summary>
    public void SetStatsActive(bool active)
    {
        statsActive = active;
        if (ready) Refresh();
    }

    /// <summary>Saves the selection and shows the models. If the parts control the stats, it also shows and saves the stats.</summary>
    void Refresh()
    {
        if (catalog == null) return;

        var selected = new List<ShipPart>();
        // The segments of the stat display: the base ship first, then one segment for each part.
        var contributions = new List<ShipStats> { catalog.baseStats };
        var colors = new List<Color> { baseColor };
        if (slots != null)
        {
            foreach (Slot slot in slots)
            {
                if (slot == null || slot.row == null) continue;
                if (!partsOfRow.TryGetValue(slot.row, out List<ShipPart> parts) || parts.Count == 0) continue;
                ShipPart part = parts[Mathf.Clamp(slot.row.SelectedIndex, 0, parts.Count - 1)];
                selected.Add(part);
                contributions.Add(part.statChange);
                colors.Add(slot.color);
                ShipLoadout.SetIndex(slot.category, slot.row.SelectedIndex);
            }
        }

        // The selection gives the look of the ship in each stats mode.
        if (preview != null) preview.BuildFromLoadout();
        if (!statsActive) return;

        // Make each stat row long enough for the largest value that the parts can give.
        ShipStats largest = catalog.LargestPossible();
        int length = 1;
        for (int i = 0; i < ShipStats.Count; i++) length = Mathf.Max(length, Mathf.CeilToInt(largest.Get(i)));

        StatPips[] rows = StatRows();
        var amounts = new float[contributions.Count];
        for (int stat = 0; stat < ShipStats.Count; stat++)
        {
            if (rows[stat] == null) continue;
            for (int i = 0; i < contributions.Count; i++) amounts[i] = contributions[i].Get(stat);
            rows[stat].SetLength(length);
            rows[stat].Show(amounts, colors);
        }

        // The race reads the stats for the flight, and the selection for the look.
        ActiveShipStats.Current = catalog.Combine(selected);
    }

    /// <summary>The stat rows, in the order of <see cref="ShipStats.Get"/>.</summary>
    StatPips[] StatRows() => new[] { topSpeedPips, accelerationPips, handlingPips, weightPips };

    public void StartRace()
    {
        SceneManager.LoadScene(raceScene);
    }
}
