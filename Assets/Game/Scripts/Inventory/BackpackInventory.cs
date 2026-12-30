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
        if (data == null)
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

    public bool AddPotion(HealingPotionItem newPotion)
    {
        if (newPotion == null)
            return false;

        foreach (InventoryItem inventoryItem in items)
        {
            if (inventoryItem is HealingPotionItem potion)
            {
                if (potion.amount >= 5)
                {
                    Debug.Log("Healing Potion slot is full.");
                    return false;
                }

                int canAdd = Mathf.Min(newPotion.amount, 5 - potion.amount);

                potion.amount += canAdd;

                Debug.Log(
                    $"Added {canAdd} Healing Potion. Current: {potion.amount}"
                );

                OnInventoryChanged?.Invoke();
                SaveSystem.Instance.SaveBackpack();

                return true;
            }
        }

        if (newPotion.amount > 5)
            newPotion.amount = 5;

        if (IsFull())
        {
            Debug.Log("Backpack is full.");
            return false;
        }

        items.Add(newPotion);

        Debug.Log($"Created Healing Potion stack x{newPotion.amount}");

        OnInventoryChanged?.Invoke();
        SaveSystem.Instance.SaveBackpack();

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
            if (equipment.isEquipped)
            {
                Debug.Log("Cannot remove equipped equipment.");
                return null;
            }

            items.RemoveAt(slotIndex);

            OnInventoryChanged?.Invoke();

            Debug.Log($"Removed equipment: {equipment.data.name}");

            SaveSystem.Instance.SaveBackpack();
            SaveSystem.Instance.SaveEquipmentManager();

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

            bool itemRemoved = false;

            if (material.amount <= 0)
            {
                items.RemoveAt(slotIndex);
                itemRemoved = true;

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

            if (itemRemoved)
                SaveSystem.Instance.SaveEquipmentManager();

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

        SaveSystem.Instance.SaveBackpack(equipmentIndicesChanged: true);

        return true;
    }

    public bool RemovePotion(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= items.Count)
            return false;

        if (items[slotIndex] is HealingPotionItem potion)
        {
            potion.amount--;

            bool itemRemoved = false;

            if (potion.amount <= 0)
            {
                items.RemoveAt(slotIndex);
                itemRemoved = true;
            }

            OnInventoryChanged?.Invoke();

            SaveSystem.Instance.SaveBackpack();

            if (itemRemoved)
                SaveSystem.Instance.SaveEquipmentManager();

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
               equipment.data.tier == EquipmentTier.Basic && equipment.data.maxDurability > 0 &&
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

        SaveSystem.Instance.SaveBackpack(equipmentIndicesChanged: true);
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

    public bool UsePotion()
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is HealingPotionItem potion)
            {
                potion.amount--;

                bool itemRemoved = false;

                if (potion.amount <= 0)
                {
                    items.RemoveAt(i);
                    itemRemoved = true;
                }

                OnInventoryChanged?.Invoke();

                SaveSystem.Instance.SaveBackpack();

                if (itemRemoved)
                    SaveSystem.Instance.SaveEquipmentManager();

                Debug.Log("Used 1 Healing Potion.");

                return true;
            }
        }

        Debug.Log("No Healing Potion available.");

        return false;
    }

    public bool HasPotion()
    {
        foreach (InventoryItem item in items)
        {
            if (item is HealingPotionItem potion && potion.amount > 0)
                return true;
        }

        return false;
    }
}
