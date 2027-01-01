using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class SaveSystem
{
    [SerializeField] private bool useLevelGear;
    [SerializeField] private CraftingSystem levelForge;
    [SerializeField] private LevelGearSO[] startingGear;
    public bool UseLevelGear => useLevelGear;
    private readonly Dictionary<int, LevelGearSO> levelCatalog = new();

    private void LoadLevelCatalog()
    {
        levelCatalog.Clear();
        if (startingGear == null || startingGear.Length != 6)
            throw new InvalidDataException("Expected six starting gear items.");
        foreach (var first in startingGear)
        {
            if (!first || first.level != 1)
                throw new InvalidDataException("Starting gear must be level 1.");
            for (var gear = first; gear != null; gear = gear.nextLevel)
            {
                if (gear.nextLevel && !gear.CanAdvance)
                    throw new InvalidDataException($"Invalid next level for {gear.name}");
                levelCatalog.Add(gear._ID, gear);
            }
        }
    }

    private void StartLevelGear(HomeSaveData data)
    {
        // Only the new profile is converted. Preserve the original character's file.
        data.equipmentManagerSaveData ??= new EquipmentManagerSaveData();
        data.equipmentManagerSaveData.items ??= new List<EquipmentItemSaveData>();
        data.forgeItem = new EquipmentItemSaveData { id = -1 };
        foreach (var gear in levelCatalog.Values)
            if (gear.level == 1)
                data.equipmentManagerSaveData.items.Add(new EquipmentItemSaveData
                    { id = gear._ID, durability = gear.maxDurability });
        data.levelGearInitialized = true;
    }

    private bool StoreIncompatibleEquipment(HomeSaveData data)
    {
        var equipped = data.equipmentManagerSaveData.items;
        data.equipmentInventorySaveData ??= new EquipmentInventorySaveData();
        var storage = data.equipmentInventorySaveData.items ??= new List<EquipmentItemSaveData>();
        bool changed = false;
        for (int i = equipped.Count - 1; i >= 0; i--)
        {
            var item = equipped[i];
            if (levelCatalog.ContainsKey(item.id)) continue;
            if (FindEquipmentSO(item.id) is not EquipmentSO)
                throw new InvalidDataException($"Unknown equipment ID {item.id}");
            if (data.backpackSaveData.items.Count < backpackInventory.maxSlot)
                data.backpackSaveData.items.Add(new BackpackItemSaveData
                    { itemType = BackpackItemType.Equipment, id = item.id, durability = item.durability });
            else
                storage.Add(item);
            equipped.RemoveAt(i);
            changed = true;
        }
        return changed;
    }

    // A level ID identifies both the equipment type and its progression.
    private void ValidateLevelGear(HomeSaveData data)
    {
        int seen = 0;
        void Check(int id, int durability, bool levelOnly = false)
        {
            if (!levelOnly && !levelCatalog.ContainsKey(id) && FindEquipmentSO(id) is EquipmentSO)
                return;
            if (!levelCatalog.TryGetValue(id, out var gear) || durability < 0 ||
                durability > gear.maxDurability || (seen & (1 << (int)gear.type)) != 0)
                throw new InvalidDataException($"Invalid or duplicate level gear ID {id}");
            seen |= 1 << (int)gear.type;
        }
        foreach (var item in data.equipmentManagerSaveData.items) Check(item.id, item.durability, true);
        foreach (var item in data.equipmentInventorySaveData.items) Check(item.id, item.durability);
        foreach (var item in data.backpackSaveData.items)
            if (item.itemType == BackpackItemType.Equipment) Check(item.id, item.durability);
        if (data.repairStorageSaveData?.id >= 0)
            Check(data.repairStorageSaveData.id, data.repairStorageSaveData.durability);
        if (data.forgeItem?.id > 0) Check(data.forgeItem.id, data.forgeItem.durability, true);
        if (seen != (1 << System.Enum.GetValues(typeof(EquipmentType)).Length) - 1)
            throw new InvalidDataException("Missing level gear. Save was not overwritten.");
    }

    // The forge holds one piece. Check the other types wherever the player left them.
    internal bool HasRequiredGearLevels(LevelGearSO target, out LevelGearSO lowest)
    {
        lowest = null;
        foreach (var first in startingGear)
        {
            if (first.type == target.type) continue;
            var other = FindOwnedLevelGear(first.type);
            if (other == null)
            {
                lowest = null;
                return false;
            }
            if (other.level < target.level && (lowest == null || other.level < lowest.level))
                lowest = other;
        }
        return lowest == null;
    }

    private LevelGearSO FindOwnedLevelGear(EquipmentType type)
    {
        if (equipmentManager.GetEquippedItem((int)type)?.data is LevelGearSO equipped &&
            equipped.type == type) return equipped;
        if (repairStorage.currentItem?.data is LevelGearSO repair && repair.type == type)
            return repair;
        foreach (var item in backpackInventory.GetItems())
            if (item is EquipmentItem gear && gear.data is LevelGearSO bag && bag.type == type)
                return bag;
        foreach (var item in equipmentInventory.GetItems())
            if (item?.data is LevelGearSO stored && stored.type == type)
                return stored;
        return null;
    }

    public void SaveForge()
    {
        if (!isLoaded || !useLevelGear) return;
        var data = JsonUtility.FromJson<HomeSaveData>(File.ReadAllText(homeSavePath));
        var item = levelForge.ForgeItem;
        data.forgeItem = new EquipmentItemSaveData
            { id = item?.data._ID ?? -1, durability = item?.durability ?? 0 };
        data.backpackSaveData = SaveBackpackData();
        SnapshotMaterials(data);
        WriteSaveFile(data);
    }
}
