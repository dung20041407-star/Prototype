using System;
using System.Collections.Generic;

[Serializable]
public class HomeSaveData
{
    public int mpVersion;

    public bool MigrateMP()
    {
        if (mpVersion >= 1) return false;
        // Old saves used 1 base MP and one additional MP per upgrade.
        int upgrades = Math.Max(1, playerSaveData.summonCapacity) - 1;
        playerSaveData.summonCapacity = PlayerStats.StartingMP + upgrades;
        mpVersion = 1;
        return true;
    }

    public int durabilityVersion;
    public int equipmentVersion;
    public bool levelGearInitialized;
    public EquipmentItemSaveData forgeItem;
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

        // Legacy durability lives in the backpack until equipment migration.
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
    public int spentMP;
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
    public List<EquipmentItemSaveData> items = new();
}

// Read old slot indices only when converting a pre-migration file.
[Serializable]
internal class LegacyEquipmentSave
{
    public LegacyEquipmentSlots equipmentManagerSaveData;
}

[Serializable]
internal class LegacyEquipmentSlots
{
    public int clubBackpackSlotIndex = -1;
    public int spearBackpackSlotIndex = -1;
    public int armorBackpackSlotIndex = -1;
    public int greavesBackpackSlotIndex = -1;
    public int gauntletsBackpackSlotIndex = -1;
    public int bootsBackpackSlotIndex = -1;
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
    public int mpAmount;
    public int amount;
}
[Serializable]
public class DisassemblerSaveData
{
    public BackpackItemType itemType;
    public int id;
    public int durability;
}
