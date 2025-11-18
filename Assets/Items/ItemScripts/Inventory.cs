using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    public static Action<ItemData> ItemAdded;

    private static Inventory instance;

    public static Inventory Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new Inventory();
            }
            return instance;
        }
    }

    private bool isInitialized = false;
    public bool IsInitialized { get { return isInitialized; } }

    public const int MaxItemNumber = 25;

    private List<ItemData> items = new List<ItemData>();
    public List<ItemData> Items => items;

    private int keyNumber = 0;
    public int KeyNumber { get { return keyNumber; } }

    private Inventory() { }

    public void Initialize()
    {
        if (isInitialized)
        {
            return;
        }

        ItemInteractable.ItemCollected += OnItemCollected;
        InputItemInteractable.ItemCollected += OnItemCollected;
        isInitialized = true;
    }

    private bool OnItemCollected(ItemData data, GameObject source)
    {
        if (data != null && !string.IsNullOrEmpty(data.ItemName))
        {
            if (items.Count < MaxItemNumber)
            {
                items.Add(data);
                ItemAdded?.Invoke(data);
                //PrintItems();
                return true;
            }
            else
            {
                Debug.LogError($"WARNING! Cannot add item {data.ItemName} from {source.name} to inventory. Maximum item number reached.");
                return false;
            }
        }

        else
        {
            Debug.LogError($"WARNING! Cannot add item to inventory. Item data or item name from source {source.name} is null.");
            return false;
        }
    }

    public ItemData GetItemData(string itemName)
    {
        ItemData searchedData = items.Find(itemElement => itemElement.ItemName == itemName);

        if (searchedData != null)
        {
            return searchedData;
        }

        else
        {
            Debug.LogWarning($"WARNING! Item data {itemName} could not befound in inventory");
            return null;
        }
    }

    public bool ContainsItem(ItemData itemData)
    {
        if (items.Contains(itemData))
        {
            return true;
        }

        return false;
    }

    public bool RemoveItem(ItemData itemData)
    {
        if (items.Contains(itemData))
        {
            items.Remove(itemData);
            return true;
        }

        return false;
    }

    private void PrintItems()
    {
        foreach (ItemData item in items) 
        {
            Debug.Log(item.ItemName);
        }
    }

    public void AddKey()
    {
        keyNumber++;
        UserInterfaceManager.Instance.HUD.UpdateKeyNumberText(keyNumber);
    }

    public bool RemoveKey() 
    {
        Debug.Log($"Keynumber: {keyNumber}");
        // Cumbersome version because of racing condition with input interaction scripts
        // Called a second time before below zero checked when writing keynumber-- IF keynumber <= 0...
        int newKeyNumber = keyNumber - 1;
        
        if (newKeyNumber >= 0)
        {
            keyNumber = newKeyNumber;
            Debug.Log($"Keynumber: {keyNumber}");
            UserInterfaceManager.Instance.HUD.UpdateKeyNumberText(keyNumber);
            return true;
        }

        return false;
    }
}
