using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private EquipmentInventory equipmentInventory;
    [SerializeField] private AdvancedMaterialInventory advancedMaterialInventory;
    [SerializeField] private HealingPotionStorage healingPotionStorage;
    public void TransferEquipmentFromBackpackInventoryToEquipmentInventory(BackpackInventory from, EquipmentInventory to, int slotIndex)
    {
        if (to.IsFull())
        {
            Debug.Log("Equipment inventory is full!");
            return;
        }

        InventoryItem item = from.GetItem(slotIndex);

        if (item == null)
            return;

        if (item is not EquipmentItem)
        {
            Debug.Log("This item is not equipment.");
            return;
        }

        if (!from.TakeEquipment(slotIndex, out var equipment)) return;
        to.Add(equipment);
        from.NotifyInventoryChanged();
        SaveSystem.Instance.SaveEquipmentInventory();

    }
    public void TransferEquipmentFromEquipmentInventoryToBackpackInventory(EquipmentInventory from,BackpackInventory to,int slotIndex)
    {
        if (to.IsFull())
        {
            Debug.Log("Backpack is full!");
            return;
        }
        EquipmentItem item = from.Remove(slotIndex);

        if (item == null)
            return;
        if (!to.ReturnEquipment(item))
        {
            from.Add(item);
            return;
        }
        to.NotifyInventoryChanged();
        SaveSystem.Instance.SaveEquipmentInventory();
    }
    public void TransferAdvancedMaterialFromBackpackInventoryToAdvancedMaterialInventory(BackpackInventory from, AdvancedMaterialInventory to, int slotIndex)
    {
        InventoryItem item = from.GetItem(slotIndex);

        if (item == null)
            return;

        if (item is not AdvancedMaterialItem)
        {
            Debug.Log("This item is not advanced material.");
            return;
        }

        AdvancedMaterialItem advancedMaterial = (AdvancedMaterialItem)from.Remove(slotIndex);

        if (advancedMaterial == null)
            return;

        if (!to.Add(advancedMaterial))
        {
            from.Add(advancedMaterial);
            Debug.Log("Transfer failed. Returned material to backpack.");
        }
        SaveSystem.Instance.SaveAdvancedMaterialInventory();
    }
    public void TransferAdvancedMaterialFromAdvancedMaterialInventoryToBackpackInventory(AdvancedMaterialInventory from, BackpackInventory to, int slotIndex)
    {
        AdvancedMaterialItem item = from.RemoveItem(slotIndex);
        SaveSystem.Instance.SaveAdvancedMaterialInventory();

        if (item == null)
            return;

        if (!to.Add(item))
        {
            from.Add(item);
            Debug.Log("Transfer failed. Returned material.");
        }
    }
    public void TransferHealingPotionFromHealingPotionStorageToBackpackInventory(HealingPotionStorage from, BackpackInventory to)
    {
        TakePotion(from, to, false);
    }

    private static void TakePotion(HealingPotionStorage from, BackpackInventory to, bool mp)
    {
        var item = from.RemovePotion(1, mp);
        if (item == null) return;
        if (!to.AddPotion(item, save: false))
        {
            from.AddPotion(1, mp);
            return;
        }
        SaveSystem.Instance.SaveHealingPotionStorage();
    }

    public void TransferHealingPotionFromBackpackInventoryToHealingPotionStorage(BackpackInventory from, HealingPotionStorage to, int slotIndex)
    {
        if (from.GetItem(slotIndex) is not HealingPotionItem item) return;
        bool mp = item.data.RestoresMP;
        if (to.AtMaxCapacity(mp) || !from.RemovePotion(slotIndex, save: false)) return;
        to.AddPotion(1, mp);
        SaveSystem.Instance.SaveHealingPotionStorage();
    }

    public void TakeOutMPPotion() => TakePotion(healingPotionStorage, backpackInventory, true);

    public void TakeOutHealingPotion()
    {
        TransferHealingPotionFromHealingPotionStorageToBackpackInventory(
            healingPotionStorage,
            backpackInventory
        );
    }
}
