using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    [Header("Texts")]
    public TMP_Text levelText;
    public TMP_Text atkText;
    public TMP_Text defText;
    public TMP_Text spdText;

    public GameObject panel;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void TogglePanel()
    {
        if (panel != null)
        {
            panel.SetActive(!panel.activeSelf);
            if (panel.activeSelf) Refresh();
        }
    }

    public void Refresh()
    {
        var s = PlayerStats.Instance;
        if (s == null) return;

        if (levelText != null) levelText.text = "" + s.level;
        if (atkText != null) atkText.text = "" + s.atk;
        if (defText != null) defText.text = "" + s.def;
        if (spdText != null) spdText.text = Mathf.RoundToInt(s.spd).ToString();
    }
}
