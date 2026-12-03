using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows one stat as a row of pips. The row can show the stat in segments,
/// one colour for each segment. It knows numbers and colours only, not the parts.
/// </summary>
public class StatPips : MonoBehaviour
{
    [Tooltip("The pips, from the first to the last.")]
    public Image[] pips;
    public Color onColor = new Color(1f, 0.84f, 0.906f, 1f);
    public Color offColor = new Color(1f, 1f, 1f, 0.06f);
    [Tooltip("The width of the full row. The pips become smaller when the row has more pips.")]
    public float rowWidth = 262f;
    [Tooltip("The space between two pips, as a fraction of the pip size.")]
    public float spaceFraction = 0.36f;

    /// <summary>Makes the row longer or shorter. New pips are copies of the first pip.</summary>
    public void SetLength(int length)
    {
        if (pips == null || pips.Length == 0 || pips[0] == null || length < 1) return;

        var list = new List<Image>(pips);
        while (list.Count < length)
        {
            Image copy = Instantiate(pips[0], pips[0].transform.parent);
            copy.name = "Pip" + (list.Count + 1);
            list.Add(copy);
        }
        for (int i = 0; i < list.Count; i++)
            if (list[i] != null) list[i].gameObject.SetActive(i < length);
        pips = list.ToArray();

        // Divide the row width between the pips and the spaces.
        float size = rowWidth / (length + (length - 1) * spaceFraction);
        var group = GetComponent<HorizontalLayoutGroup>();
        if (group != null) group.spacing = size * spaceFraction;
        foreach (Image pip in pips)
        {
            var element = pip != null ? pip.GetComponent<LayoutElement>() : null;
            if (element == null) continue;
            element.preferredWidth = size;
            element.preferredHeight = size;
        }
    }

    /// <summary>Lights the number of pips that is nearest to the value, in one colour.</summary>
    public void Show(float value)
    {
        Show(new[] { value }, new[] { onColor });
    }

    /// <summary>
    /// Lights the pips in segments. The first segment starts at the first pip,
    /// and each subsequent segment starts where the previous segment stops.
    /// </summary>
    public void Show(IList<float> amounts, IList<Color> colors)
    {
        if (pips == null) return;

        int pip = 0;
        float total = 0f;
        for (int segment = 0; segment < amounts.Count; segment++)
        {
            total += amounts[segment];
            int end = Mathf.RoundToInt(total);
            for (; pip < end && pip < pips.Length; pip++)
                if (pips[pip] != null) pips[pip].color = colors[segment];
        }
        for (; pip < pips.Length; pip++)
            if (pips[pip] != null) pips[pip].color = offColor;
    }
}
