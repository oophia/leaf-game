using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;  // <---- ADD THIS


public class InventoryManager : MonoBehaviour
{
    private static InventoryManager _instance;
    public static InventoryManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<InventoryManager>();
            }
            return _instance;
        }
    }

    public Transform inventoryContent; // Reference to UI Content Panel
    public GameObject inventoryItemPrefab; // Prefab for inventory items

    private List<Item> inventory = new List<Item>(); // Store collected items

    // Check if the player has a specific item
    public bool HasItem(Item itemToCheck)
{
    return inventory.Contains(itemToCheck);
}


    // Add an item to the player's inventory
    public void AddItem(Item newItem)
    {
        if (!inventory.Contains(newItem))
        {
            inventory.Add(newItem);
            Debug.Log(newItem.itemName + " has been added to the inventory.");
            UpdateInventoryUI();
        }
    }

    // Remove an item
    public void RemoveItem(Item itemToRemove)
    {
        if (inventory.Contains(itemToRemove))
        {
            inventory.Remove(itemToRemove);
            Debug.Log(itemToRemove.itemName + " has been removed from the inventory.");
            UpdateInventoryUI();
        }
    }

    // Update the Inventory UI
    public void UpdateInventoryUI()
{
    // Clear old items
    foreach (Transform child in inventoryContent)
    {
        Destroy(child.gameObject);
    }

    // Populate inventory UI with new items
    foreach (Item item in inventory)
    {
        Debug.Log($"Instantiating UI for {item.itemName}");

        GameObject itemGO = Instantiate(inventoryItemPrefab, inventoryContent);

        // Assign item image
        Image icon = itemGO.transform.Find("ItemIcon").GetComponent<Image>();
        if (icon != null && item.itemIcon != null) 
        {
            icon.sprite = item.itemIcon;
        }

        // Assign item name text
        TextMeshProUGUI text = itemGO.transform.Find("ItemName").GetComponent<TextMeshProUGUI>();
        if (text != null)
        {
            text.text = item.itemName;
        }
    }
}



    public void PrintInventory()
    {
        string inventoryList = "Inventory: ";
        foreach (var item in inventory)
        {
            inventoryList += item.itemName + ", ";
        }
        Debug.Log(inventoryList);
    }
}
