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

    public const int MaxItemNumber = 100;

    private List<ItemData> items = new List<ItemData>();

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
        keyNumber--;
        if (keyNumber >= 0)
        {
            UserInterfaceManager.Instance.HUD.UpdateKeyNumberText(keyNumber);
            return true;
        }

        else 
        {
            keyNumber = 0;
            return false;
        }
    }
}
