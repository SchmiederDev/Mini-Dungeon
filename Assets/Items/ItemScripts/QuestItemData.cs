using UnityEngine;

public class QuestItemData : ItemData
{
    [SerializeField]
    private int questId;
    public int QuestId { get { return questId; } }

    [SerializeField]
    private string questName;
    public string QuestName { get { return questName; } }
}
