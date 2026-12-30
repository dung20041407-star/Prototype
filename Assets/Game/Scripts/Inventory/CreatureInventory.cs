using System;
using System.Collections.Generic;

public class CreatureInventory : ItemInventoryBase
{
    public const int Capacity = 20;
    private readonly List<CreatureItem> items = new(Capacity);
    public IReadOnlyList<CreatureItem> Items => items;
    public event Action OnInventoryChanged;

    public bool Deposit(BackpackInventory backpack, int index)
    {
        if (items.Count >= Capacity || backpack.GetItem(index) is not CreatureItem creature ||
            creature.data == null || creature.isSummoned || items.Contains(creature))
            return false;

        // Backpack saves both inventories during removal, so update storage first.
        items.Add(creature);
        if (!backpack.RemoveCreature(creature))
        {
            items.RemoveAt(items.Count - 1);
            return false;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool Withdraw(BackpackInventory backpack, int index)
    {
        if (index < 0 || index >= items.Count || backpack.IsFull())
            return false;

        CreatureItem creature = items[index];
        items.RemoveAt(index);
        if (!backpack.Add(creature))
        {
            items.Insert(index, creature);
            return false;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public void Restore(List<StoredCreatureData> saved, Func<int, CreatureSO> resolve)
    {
        items.Clear();
        if (saved != null)
        {
            foreach (var entry in saved)
            {
                if (items.Count == Capacity) break;
                if (entry == null) continue;
                CreatureSO species = resolve(entry.id);
                if (species != null)
                    items.Add(new CreatureItem(species, entry.currentHp));
                else
                    UnityEngine.Debug.LogWarning($"Unknown stored Creature ID {entry.id}");
            }
        }
        OnInventoryChanged?.Invoke();
    }
}
