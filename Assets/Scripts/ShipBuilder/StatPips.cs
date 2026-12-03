using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows one stat as a row of pips. It knows a number only, not the parts.
/// </summary>
public class StatPips : MonoBehaviour
{
    [Tooltip("The pips, from the first to the last.")]
    public Image[] pips;
    public Color onColor = new Color(1f, 0.84f, 0.906f, 1f);
    public Color offColor = new Color(1f, 1f, 1f, 0.06f);

    /// <summary>Lights the number of pips that is nearest to the value.</summary>
    public void Show(float value)
    {
        if (pips == null) return;
        int lit = Mathf.RoundToInt(value);
        for (int i = 0; i < pips.Length; i++)
            if (pips[i] != null) pips[i].color = i < lit ? onColor : offColor;
    }
}
