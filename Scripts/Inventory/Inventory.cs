using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    [Header("Settings")]
    public int maxSlots = 20;

    [Header("Data")]
    public List<InventorySlot> slots = new List<InventorySlot>();

    [Header("UI")]
    public InventoryUI ui;

    [Header("Drop Settings")]
    public GameObject worldItemPrefab;
    public Transform dropPoint;

    [Header("Selected Item")]
    public ItemData selectedItem;
    public InventorySlot selectedSlot;

    [System.Serializable]
    public class InventoryItem
    {
        public ItemData item;
        public int amount;
    }

    public List<InventoryItem> items = new List<InventoryItem>();

    public delegate void OnInventoryChanged();
    public static event OnInventoryChanged InventoryChanged;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        RefreshUI();
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null)
        {
            Debug.LogWarning("Item null!");
            return false;
        }

        if (amount <= 0)
        {
            Debug.LogWarning("Amount must be greater than 0!");
            return false;
        }

        InventorySlot slot = slots.Find(s => s.item == item);

        if (slot != null)
        {
            slot.amount += amount;
        }
        else
        {
            if (slots.Count >= maxSlots)
            {
                Debug.Log("Inventory full!");
                return false;
            }

            slots.Add(new InventorySlot(item, amount));
        }

        RefreshUI();
        return true;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        if (item == null)
            return false;

        if (amount <= 0)
            return false;

        InventorySlot slot = slots.Find(s => s.item == item);
        if (slot == null || slot.amount < amount)
            return false;

        slot.amount -= amount;

        if (slot.amount <= 0)
        {
            slots.Remove(slot);

            if (selectedSlot == slot)
            {
                selectedSlot = null;
                selectedItem = null;
                ItemSlotUI.ClearSelection();
            }
        }

        RefreshUI();
        return true;
    }

    void RefreshUI()
    {
        if (ui != null)
        {
            ui.RefreshUI();
        }
        else
        {
            Debug.LogWarning("InventoryUI chưa được gán!");
        }
        // Trigger event
        InventoryChanged?.Invoke();
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        InventorySlot slot = slots.Find(s => s.item == item);
        return slot != null && slot.amount >= amount;
    }

    public void DropItem(ItemData item, int amount = 1)
    {
        if (!HasItem(item, amount))
            return;

        if (worldItemPrefab == null)
        {
            Debug.LogError("Missing worldItemPrefab!");
            return;
        }

        if (dropPoint == null)
        {
            Debug.LogError("Missing dropPoint!");
            return;
        }

        GameObject go = Instantiate(worldItemPrefab, dropPoint.position, Quaternion.identity);
        WorldItem wi = go.GetComponent<WorldItem>();

        if (wi == null)
        {
            Debug.LogError("worldItemPrefab missing WorldItem component!");
            Destroy(go);
            return;
        }

        wi.item = item;
        wi.amount = amount;

        RemoveItem(item, amount);
    }

    public void SetSelectedItem(InventorySlot slot)
    {
        selectedSlot = slot;
        selectedItem = slot != null ? slot.item : null;

        if (selectedItem != null)
            Debug.Log("Selected item: " + selectedItem.itemName);
        else
            Debug.Log("Selected item cleared");
    }

    public int GetItemCount(ItemData item)
    {
        InventorySlot slot = slots.Find(s => s.item == item);
        if (slot != null) return slot.amount;
        return 0;
    }
}
