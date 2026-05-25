using UnityEngine;
using TMPro;

public class QuestUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Color normalColor = Color.white;
    public Color completeColor = Color.yellow;

    void Start()
    {
        panel.SetActive(false);
    }

    public void UpdateQuest(string title, string description, bool complete)
    {
        panel.SetActive(true);
        titleText.text = title;
        descriptionText.text = description;
        titleText.color = complete ? completeColor : normalColor;
        descriptionText.color = complete ? completeColor : normalColor;
    }
}
