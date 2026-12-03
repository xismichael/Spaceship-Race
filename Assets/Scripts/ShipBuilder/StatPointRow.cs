using UnityEngine;

/// <summary>
/// One row of the Points page: one stat with a minus button, a value, and a
/// plus button. The row holds the controls only. The Points page uses them.
/// </summary>
public class StatPointRow : MonoBehaviour
{
    public TMPro.TMP_Text valueLabel;
    public UnityEngine.UI.Button minusButton;
    public UnityEngine.UI.Button plusButton;
}
