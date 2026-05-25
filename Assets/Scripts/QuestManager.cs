using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public string questName = "Holy Monk's Request";
    public string questDescription = "Kill {0}/{1} Devils";
    public int killGoal = 5;

    private int killCount;
    private bool questActive;
    private bool questComplete;

    public QuestUI ui;

    void Awake()
    {
        Instance = this;
    }

    public void StartQuest()
    {
        if (questComplete) return;
        questActive = true;
        ui?.UpdateQuest(questName, string.Format(questDescription, killCount, killGoal), false);
    }

    public void RegisterKill()
    {
        if (!questActive || questComplete) return;
        killCount++;

        if (killCount >= killGoal)
        {
            questComplete = true;
            ui?.UpdateQuest(questName, "Quest Complete!", true);
        }
        else
        {
            ui?.UpdateQuest(questName, string.Format(questDescription, killCount, killGoal), false);
        }
    }
}
