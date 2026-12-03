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
    }

    public PartCatalog catalog;
    [Tooltip("One row for each part category.")]
    public Slot[] slots;

    [Header("Stat display")]
    public StatPips topSpeedPips;
    public StatPips accelerationPips;
    public StatPips handlingPips;
    public StatPips weightPips;

    [Header("Race")]
    public Button startButton;
    public string raceScene = "Race";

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
                slot.row.SetOptions(names, PlayerPrefs.GetInt(SelectionKey(slot.category), 0));
                slot.row.SelectionChanged += OnSelectionChanged;
            }
        }

        if (startButton != null) startButton.onClick.AddListener(StartRace);
        Refresh();
    }

    void OnSelectionChanged(PartSelectorRow row) => Refresh();

    /// <summary>Calculates the stats of the selected parts, shows them, and saves them for the race.</summary>
    void Refresh()
    {
        if (catalog == null) return;

        var selected = new List<ShipPart>();
        if (slots != null)
        {
            foreach (Slot slot in slots)
            {
                if (slot == null || slot.row == null) continue;
                if (!partsOfRow.TryGetValue(slot.row, out List<ShipPart> parts) || parts.Count == 0) continue;
                selected.Add(parts[Mathf.Clamp(slot.row.SelectedIndex, 0, parts.Count - 1)]);
                PlayerPrefs.SetInt(SelectionKey(slot.category), slot.row.SelectedIndex);
            }
        }

        ShipStats stats = catalog.Combine(selected);
        if (topSpeedPips != null) topSpeedPips.Show(stats.topSpeed);
        if (accelerationPips != null) accelerationPips.Show(stats.acceleration);
        if (handlingPips != null) handlingPips.Show(stats.handling);
        if (weightPips != null) weightPips.Show(stats.weight);

        // The race reads the stats only. It does not read the parts.
        ActiveShipStats.Current = stats;
    }

    public void StartRace()
    {
        Refresh();
        SceneManager.LoadScene(raceScene);
    }

    static string SelectionKey(PartCategory category) => "SelectedPart_" + category;
}
