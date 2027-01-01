using UnityEngine;

public class EquipmentItem : InventoryItem
{
    public GearDefinition data;

    public int durability;
    public bool IsLevelGear => data is LevelGearSO;

    public bool isEquipped { get; internal set; }

    public EquipmentItem(GearDefinition data)
    {
        this.data = data;
        this.durability = data.maxDurability;
    }
}
