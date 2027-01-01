using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class RepairStorage : MonoBehaviour
{
    public EquipmentItem currentItem;

    public event Action OnCurrentItemChanged;

    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private SaveSystem saveSystem;

    [SerializeField] private int slotIndex;

    public bool SetItem(int slotIndex)
    {
        if (currentItem != null)
        {
            Debug.Log("Repair storage is already occupied.");
            return false;
        }

        InventoryItem item = backpackInventory.GetItem(slotIndex);

        if (item == null)
        {
            Debug.Log("No item in this backpack slot.");
            return false;
        }

        if (item is not EquipmentItem)
        {
            Debug.Log("Selected item is not equipment.");
            return false;
        }

        if (!backpackInventory.TakeEquipment(slotIndex, out var equipmentItem))
            return false;

        currentItem = equipmentItem;
        OnCurrentItemChanged?.Invoke();

        Debug.Log($"Moved {equipmentItem.data._itemName} to Repair Storage.");
        SaveSystem.Instance.SaveRepairStorage();
        backpackInventory.NotifyInventoryChanged();

        return true;
    }

    public void TakeOutItem()
    {
        if (currentItem == null)
            return;

        if (!backpackInventory.ReturnEquipment(currentItem))
            return;

        currentItem = null;
        SaveSystem.Instance.SaveRepairStorage();
        backpackInventory.NotifyInventoryChanged();
        OnCurrentItemChanged?.Invoke();
    }

    public bool HasItem()
    {
        return currentItem != null;
    }
    public void NotifyCurrentItemChanged()
    {
        OnCurrentItemChanged?.Invoke();
    }
}
