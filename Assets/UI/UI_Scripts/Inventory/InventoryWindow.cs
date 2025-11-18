using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryWindow : BaseWindow
{
    [SerializeField]
    RectTransform slotPanel;

    [SerializeField]
    GameObject InventorySlotPrefab;

    private List<InventorySlot> inventorySlots = new List<InventorySlot>();

    private bool hasBeenInitialized = false;

    private void CreateInventorySlots()
    {
        int slotNumber = Inventory.MaxItemNumber;
        for (int i = 0; i < slotNumber; i++) 
        {
            GameObject newSlot = Instantiate(InventorySlotPrefab, slotPanel);
            InventorySlot slotAttached = newSlot.GetComponent<InventorySlot>();
            slotAttached.OnSlotButtonClick += Hide;
            inventorySlots.Add(slotAttached);
        }
        hasBeenInitialized = true;
    }

    public override void Show()
    {
        base.Show();
        if (!hasBeenInitialized)
        {
            CreateInventorySlots();
        }
        RefreshSlots();
    }

    private void RefreshSlots()
    {
        foreach (InventorySlot slot in inventorySlots)
        {
            slot.ClearSlot();
        }

        List<ItemData> items = Inventory.Instance.Items;
        for (int i = 0; i < items.Count; i++) 
        {
            inventorySlots[i].FillSlot(items[i]);
        }
    }

    public override void Hide()
    {
        base.Hide();
    }
}
