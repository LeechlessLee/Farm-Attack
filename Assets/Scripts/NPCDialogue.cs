using UnityEngine;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    [TextArea]
    public string dialogue = "Hello, farmer!";

    private string[] lines;
    private int lineIndex;
    private DialogueBubble bubble;

    void Awake()
    {
        lines = dialogue.Split('\n');
        bubble = GetComponent<DialogueBubble>();
    }

    public void Interact()
    {
        if (lineIndex >= lines.Length)
        {
            lineIndex = 0;
            bubble?.Hide();
            return;
        }

        bubble?.Show(lines[lineIndex]);
        lineIndex++;

        QuestManager.Instance?.StartQuest();
    }
}
