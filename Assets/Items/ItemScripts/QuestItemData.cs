using UnityEngine;

[CreateAssetMenu(fileName = "New Quest Item Data", menuName = "Game Data/QuestItemData")]
public class QuestItemData : ItemData
{
    [SerializeField]
    private int questId;
    public int QuestId { get { return questId; } }

    [SerializeField]
    private string questName;
    public string QuestName { get { return questName; } }
}
