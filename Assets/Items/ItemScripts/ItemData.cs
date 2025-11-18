using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Game Data/ItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField]
    private string itemName;
    public string ItemName { get { return itemName; } }

    [SerializeField]
    private ItemType type;
    public ItemType Type { get { return type; } }

    [SerializeField]
    private Sprite itemIcon;
    public Sprite ItemIcon { get { return itemIcon; } }

    public virtual void UseItem()
    {
        Debug.Log($"Using: {ItemName}");
    }
}