using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public enum WeaponHandState
{
    Blunt,
    Sharp
}
public class EquipmentManager : MonoBehaviour
{
    [SerializeField]private List<EquipmentSlot> slots;
    [SerializeField] private BackpackInventory backpackInventory;
    public WeaponHandState currentWeaponState;

    public event Action OnEquipmentChanged;
    private void Awake()
    {
        slots = new List<EquipmentSlot>();

        EquipmentSlot clubSlot = new EquipmentSlot();
        clubSlot.type = EquipmentType.Club;
        slots.Add(clubSlot);

        EquipmentSlot spearSlot = new EquipmentSlot();
        spearSlot.type = EquipmentType.Spear;
        slots.Add(spearSlot);

        EquipmentSlot armorSlot = new EquipmentSlot();
        armorSlot.type = EquipmentType.Armor;
        slots.Add(armorSlot);

        EquipmentSlot greavesSlot = new EquipmentSlot();
        greavesSlot.type = EquipmentType.Greaves;
        slots.Add(greavesSlot);

        EquipmentSlot necklaceSlot = new EquipmentSlot();
        necklaceSlot.type = EquipmentType.Necklace;
        slots.Add(necklaceSlot);

        EquipmentSlot bootsSlot = new EquipmentSlot();
        bootsSlot.type = EquipmentType.Boots;
        slots.Add(bootsSlot);
    }
    private EquipmentSlot SlotFor(EquipmentType type)
    {
        foreach (var slot in slots)
            if (slot.type == type) return slot;
        return null;
    }

    public bool CanEquip(EquipmentItem item)
    {
        if (item?.data == null || SaveSystem.Instance == null) return false;
        return SaveSystem.Instance.UseLevelGear ? item.IsLevelGear : item.data is EquipmentSO;
    }

    public void EquipItem(EquipmentItem item)
    {
        if (!CanEquip(item)) return;
        var slot = SlotFor(item.data.type);
        if (slot != null && backpackInventory.TryExchangeEquipment(slot, item))
            CommitExchange();
    }

    public void UnequipItem(int equipmentSlotIndex)
    {
        if (GetEquippedItem(equipmentSlotIndex) == null) return;
        if (!backpackInventory.TryExchangeEquipment(slots[equipmentSlotIndex], null))
        {
            Debug.Log("Backpack is full. Equipment remains equipped.");
            return;
        }
        CommitExchange();
    }

    private void CommitExchange()
    {
        SaveSystem.Instance.SaveEquipmentManager();
        backpackInventory.NotifyInventoryChanged();
        OnEquipmentChanged?.Invoke();
    }

    internal void RestoreEquipment(List<EquipmentItem> items)
    {
        foreach (var item in items)
            if (!CanEquip(item))
                throw new InvalidOperationException("Saved equipment is incompatible with this character.");

        foreach (var slot in slots)
        {
            if (slot.equippedItem != null) slot.equippedItem.isEquipped = false;
            slot.equippedItem = null;
        }
        foreach (var item in items)
        {
            var slot = SlotFor(item.data.type);
            if (slot == null || slot.equippedItem != null)
                throw new InvalidOperationException($"Invalid slot for {item.data.name}");
            slot.equippedItem = item;
            item.isEquipped = true;
        }
        OnEquipmentChanged?.Invoke();
    }

    public bool ApplyDurabilityLoss(int amount)
    {
        if (amount <= 0) return false;

        EquipmentItem selected = null;
        int eligible = 0;
        foreach (var slot in slots)
        {
            var item = slot.equippedItem;
            if (item == null || item.durability <= 0) continue;

            // Reservoir sampling gives each usable item equal odds without a temporary list.
            eligible++;
            if (UnityEngine.Random.Range(0, eligible) == 0)
                selected = item;
        }

        if (selected == null) return false;

        selected.durability = Mathf.Max(0, selected.durability - amount);
        OnEquipmentChanged?.Invoke();
        return true;
    }

    public List<EquipmentItem> GetEquippedItems()
    {
        List<EquipmentItem> equippedItems = new List<EquipmentItem>();

        foreach (EquipmentSlot slot in slots)
        {
            if (slot.equippedItem != null)
            {
                equippedItems.Add(slot.equippedItem);
            }
        }

        return equippedItems;
    }
    public EquipmentItem GetEquippedItem(int equipmentSlotIndex)
    {
        if (equipmentSlotIndex < 0 || equipmentSlotIndex >= slots.Count)
            return null;

        return slots[equipmentSlotIndex].equippedItem;
    }
    public void SwitchWeaponState()
    {
        currentWeaponState = currentWeaponState == WeaponHandState.Blunt ? WeaponHandState.Sharp : WeaponHandState.Blunt;

        Debug.Log($"Weapon state changed to: {currentWeaponState}");

        OnEquipmentChanged?.Invoke();

    }
}
