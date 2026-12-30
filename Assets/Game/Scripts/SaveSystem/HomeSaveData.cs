using System;
using System.Collections.Generic;

[Serializable]
public class HomeSaveData
{
    public int durabilityVersion;
    public PlayerSaveData playerSaveData;
    public BasicMaterialSaveData basicMaterialSaveData;
    public BackpackSaveData backpackSaveData;
    public List<StoredCreatureData> storedCreatures;
    public EquipmentManagerSaveData equipmentManagerSaveData;
    public AdvancedMaterialInventorySaveData advancedMaterialInventorySaveData;
    public EquipmentInventorySaveData equipmentInventorySaveData;
    public RepairStorageSaveData repairStorageSaveData;
    public HealingPotionStorageSaveData healingPotionStorageSaveData;
    public DisassemblerSaveData disassemblerSaveData;

    public bool MigrateDurability()
    {
        if (durabilityVersion >= 1) return false;

        // Equipped items are references to backpack slots, not additional copies.
        if (backpackSaveData?.items != null)
            foreach (var item in backpackSaveData.items)
                if (item != null && item.itemType == BackpackItemType.Equipment)
                    item.durability *= 10;

        if (equipmentInventorySaveData?.items != null)
            foreach (var item in equipmentInventorySaveData.items)
                if (item != null) item.durability *= 10;

        if (repairStorageSaveData != null && repairStorageSaveData.id >= 0)
            repairStorageSaveData.durability *= 10;
        if (disassemblerSaveData != null && disassemblerSaveData.id >= 0 &&
            disassemblerSaveData.itemType == BackpackItemType.Equipment)
            disassemblerSaveData.durability *= 10;

        durabilityVersion = 1;
        return true;
    }
}

[Serializable]
public class PlayerSaveData
{
    public int level;
    public int currentExp;
    public int expToNextLevel;

    public int potentialPoint;
    public int summonCapacityCost;

    public int baseHp;
    public float currentHpRatio;

    public int baseHpDamage;
    public int baseStabilityDamage;
    public int baseDefense;
    public float baseAttackSpeed;
    public float baseMoveSpeed;
    public int summonCapacity;
}
[Serializable]
public class BasicMaterialSaveData
{
    public int chitinFragment;
    public int proteinFiber;
    public int softTissue;
    public int hemolymph;
}
[Serializable]
public class StoredCreatureData
{
    public int id;
    public int currentHp;
}

[Serializable]
public class BackpackSaveData
{
    public List<BackpackItemSaveData> items;
}

[Serializable]
public class BackpackItemSaveData
{
    public BackpackItemType itemType;
    public int id;

    public int durability;
    public int amount;

    public int currentHp;
}
public enum BackpackItemType
{
    Equipment,
    AdvancedMaterial,
    HealingPotion,
    Creature
}
[Serializable]
public class EquipmentManagerSaveData
{
    public int clubBackpackSlotIndex;
    public int spearBackpackSlotIndex;
    public int armorBackpackSlotIndex;
    public int greavesBackpackSlotIndex;
    public int gauntletsBackpackSlotIndex;
    public int bootsBackpackSlotIndex;
}
[Serializable]
public class AdvancedMaterialInventorySaveData
{
    public List<AdvancedMaterialItemSaveData> items;
}

[Serializable]
public class AdvancedMaterialItemSaveData
{
    public int id;
    public int amount;
}
[Serializable]
public class EquipmentInventorySaveData
{
    public List<EquipmentItemSaveData> items;
}

[Serializable]
public class EquipmentItemSaveData
{
    public int id;
    public int durability;
}
[Serializable]
public class RepairStorageSaveData
{
    public int id;
    public int durability;
}
[Serializable]
public class HealingPotionStorageSaveData
{
    public int amount;
}
[Serializable]
public class DisassemblerSaveData
{
    public BackpackItemType itemType;
    public int id;
    public int durability;
}
