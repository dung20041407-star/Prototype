using System;
using System.Collections.Generic;
using UnityEngine;

public class BackpackInventory : MonoBehaviour
{
    private List<InventoryItem> items = new();

    [Header("Test")]
    [SerializeField] private CreatureSO testCreature;
    [SerializeField] private AdvancedMaterialSO testMaterial;

    [SerializeField] public int maxSlot = 10;

    public event Action OnInventoryChanged;

    public void CreateEquipment(EquipmentSO data)
    {
        if (data == null || IsFull())
            return;

        EquipmentItem newItem = new EquipmentItem(data);

        items.Add(newItem);

        Debug.Log($"Added {newItem.data.name} to slot {items.Count - 1}");

        OnInventoryChanged?.Invoke();
    }

    public void CreateAdvancedMaterial(AdvancedMaterialSO material)
    {
        if (material == null)
            return;

        foreach (InventoryItem inventoryItem in items)
        {
            if (inventoryItem is AdvancedMaterialItem item)
            {
                if (item.data == material)
                {
                    item.amount++;

                    Debug.Log($"Increased {material.name} to {item.amount}");

                    OnInventoryChanged?.Invoke();
                    SaveSystem.Instance.SaveBackpack();

                    return;
                }
            }
        }

        AdvancedMaterialItem newItem = new AdvancedMaterialItem();

        newItem.data = material;
        newItem.amount = 1;

        if (IsFull())
        {
            Debug.Log("Backpack is full.");
            return;
        }

        items.Add(newItem);

        SaveSystem.Instance.SaveBackpack();

        Debug.Log($"Added {material.name} to slot {items.Count - 1}");

        OnInventoryChanged?.Invoke();
    }

    public bool Add(InventoryItem item)
    {
        if (item == null)
            return false;

        if (item is EquipmentItem gear && (gear.isEquipped || items.Contains(gear) || (gear.IsLevelGear && !SaveSystem.Instance.UseLevelGear)))
            return false;

        if (item is AdvancedMaterialItem newMaterial)
        {
            foreach (InventoryItem inventoryItem in items)
            {
                if (inventoryItem is AdvancedMaterialItem existingMaterial &&
                    existingMaterial.data == newMaterial.data)
                {
                    existingMaterial.amount += newMaterial.amount;

                    Debug.Log(
                        $"Added {newMaterial.amount} {newMaterial.data.name}. " +
                        $"Total: {existingMaterial.amount}"
                    );

                    OnInventoryChanged?.Invoke();
                    SaveSystem.Instance.SaveBackpack();

                    return true;
                }
            }
        }

        if (IsFull())
        {
            Debug.Log("Backpack is full.");
            return false;
        }

        items.Add(item);

        OnInventoryChanged?.Invoke();
        SaveSystem.Instance.SaveBackpack();

        return true;
    }

    public bool AddPotion(HealingPotionItem newPotion, bool save = true)
    {
        if (newPotion?.data == null || newPotion.amount <= 0 || newPotion.amount > 5)
            return false;

        var stack = items.Find(item => item is HealingPotionItem potion &&
            potion.data.RestoresMP == newPotion.data.RestoresMP) as HealingPotionItem;
        if (stack != null)
        {
            if (stack.amount + newPotion.amount > 5) return false;
            stack.amount += newPotion.amount;
        }
        else
        {
            if (IsFull()) return false;
            items.Add(newPotion);
        }

        OnInventoryChanged?.Invoke();
        if (save) SaveSystem.Instance.SaveBackpack();
        return true;
    }

    // Commit both sides before notifying UI or writing the save.
    internal bool TryExchangeEquipment(EquipmentSlot slot, EquipmentItem incoming)
    {
        EquipmentItem outgoing = slot.equippedItem;
        if (incoming == null)
        {
            if (outgoing == null || IsFull()) return false;
            items.Add(outgoing);
        }
        else
        {
            int index = items.IndexOf(incoming);
            if (index < 0 || incoming.isEquipped || incoming.data == null ||
                incoming.data.type != slot.type) return false;

            if (outgoing == null) items.RemoveAt(index);
            else items[index] = outgoing;
        }

        if (outgoing != null) outgoing.isEquipped = false;
        slot.equippedItem = incoming;
        if (incoming != null) incoming.isEquipped = true;
        return true;
    }

    internal bool TakeEquipment(int index, out EquipmentItem item)
    {
        item = GetItem(index) as EquipmentItem;
        if (item == null || item.isEquipped) return false;
        items.RemoveAt(index);
        return true;
    }

    internal bool ReturnEquipment(EquipmentItem item)
    {
        if (item == null || IsFull() || items.Contains(item) || item.isEquipped) return false;
        items.Add(item);
        return true;
    }

    public InventoryItem Remove(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= items.Count)
        {
            Debug.Log("Remove failed: Invalid slot index.");
            return null;
        }

        InventoryItem item = items[slotIndex];

        if (item is EquipmentItem equipment)
        {
            if (equipment.isEquipped || equipment.IsLevelGear)
            {
                Debug.Log("Cannot remove equipped equipment.");
                return null;
            }

            items.RemoveAt(slotIndex);

            OnInventoryChanged?.Invoke();

            Debug.Log($"Removed equipment: {equipment.data.name}");

            SaveSystem.Instance.SaveBackpack();

            return equipment;
        }

        if (item is AdvancedMaterialItem material)
        {
            material.amount--;

            AdvancedMaterialItem removedItem = new AdvancedMaterialItem
            {
                data = material.data,
                amount = 1
            };

            if (material.amount <= 0)
            {
                items.RemoveAt(slotIndex);

                Debug.Log($"Removed last {material.data.name}");
            }
            else
            {
                Debug.Log(
                    $"Removed 1 {material.data.name}. Remaining: {material.amount}"
                );
            }

            OnInventoryChanged?.Invoke();

            SaveSystem.Instance.SaveBackpack();

            return removedItem;
        }

        Debug.Log("Remove failed: Unsupported item type.");
        return null;
    }

    // Remove the exact CreatureItem instance from Backpack.
    public bool RemoveCreature(CreatureItem creature)
    {
        if (creature == null)
            return false;

        int index = items.IndexOf(creature);

        if (index < 0)
        {
            Debug.LogWarning(
                "Remove Creature failed: CreatureItem was not found in Backpack."
            );

            return false;
        }

        string creatureName = creature.data != null
            ? creature.data.name
            : "Unknown Creature";

        items.RemoveAt(index);

        creature.isSummoned = false;

        Debug.Log(
            $"Removed Creature: {creatureName} " +
            $"from Backpack slot {index}."
        );

        OnInventoryChanged?.Invoke();

        SaveSystem.Instance.SaveBackpack();

        return true;
    }

    public bool RemovePotion(int slotIndex, bool save = true)
    {
        if (slotIndex < 0 || slotIndex >= items.Count)
            return false;

        if (items[slotIndex] is HealingPotionItem potion)
        {
            potion.amount--;

            if (potion.amount <= 0)
            {
                items.RemoveAt(slotIndex);
            }

            OnInventoryChanged?.Invoke();

            if (save) SaveSystem.Instance.SaveBackpack();

            return true;
        }

        return false;
    }

    public InventoryItem GetItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= items.Count)
            return null;

        return items[slotIndex];
    }

    public IReadOnlyList<InventoryItem> GetItems()
    {
        return items;
    }

    public bool CanUpgrade(EquipmentItem equipment)
    {
        return equipment != null && equipment.data != null && !equipment.isEquipped &&
               equipment.data is EquipmentSO recipe && recipe.tier == EquipmentTier.Basic && equipment.data.maxDurability > 0 &&
               equipment.durability == equipment.data.maxDurability && items.Contains(equipment);
    }

    public bool TryUpgrade(EquipmentItem equipment, AdvancedMaterialItem material)
    {
        if (SaveSystem.Instance == null || !CanUpgrade(equipment) || material == null || material.amount < 1 ||
            !items.Contains(material)) return false;

        var result = SaveSystem.Instance.FindUpgrade(equipment.data, material.data);
        if (result == null) return false;

        // Replace the exact input in place. Even a full bag has room for its result.
        items[items.IndexOf(equipment)] = new EquipmentItem(result);
        if (--material.amount == 0)
            items.Remove(material);

        SaveSystem.Instance.SaveBackpack();
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool IsFull()
    {
        return items.Count >= maxSlot;
    }

    public void NotifyInventoryChanged()
    {
        OnInventoryChanged?.Invoke();
    }

    public void ClearItems()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }

    private int FindPotion(bool mp) => items.FindIndex(item =>
        item is HealingPotionItem potion && potion.amount > 0 && potion.data.RestoresMP == mp);

    public bool UsePotion(bool mp = false) => RemovePotion(FindPotion(mp));

    public bool HasPotion(bool mp = false) => FindPotion(mp) >= 0;
}
