using System;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    private ItemData item;

    public bool IsEmpty { get; private set; } = false;

    [SerializeField]
    private Image itemIcon;

    public Action OnSlotButtonClick;

    public void FillSlot(ItemData item)
    {
        IsEmpty = false;
        this.item = item;
        itemIcon.sprite = item.ItemIcon;        
        itemIcon.color = new Color(itemIcon.color.r, itemIcon.color.g, itemIcon.color.b, 1f);
    }

    public void ClearSlot()
    {
        IsEmpty = true;
        item = null;
        itemIcon.sprite = null;
        itemIcon.color = new Color(itemIcon.color.r, itemIcon.color.g, itemIcon.color.b, 0f);
    }

    public void OnInventorySlotClick()
    {
        if (!IsEmpty && item != null)
        {
            item.UseItem();
            if (item.Type != ItemType.QuestItem)
            {
                Inventory.Instance.RemoveItem(item);
            }
            OnSlotButtonClick?.Invoke();
        }
    }
}
