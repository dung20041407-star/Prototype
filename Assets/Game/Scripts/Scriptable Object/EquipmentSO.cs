using System.Collections.Generic;
using UnityEngine;
public enum EquipmentTier
{
    Basic,
    Advanced
}
public enum EquipmentType
{
    Club,
    Spear,
    Armor,
    Greaves,
    Necklace = 4,
    Boots
}
[CreateAssetMenu(menuName = "Items/Equipment")]
public class EquipmentSO : GearDefinition
{
    public EquipmentTier tier;
    public List<EquipmentEffectSO> effects;

    [Header("Upgrade recipe (Advanced only)")]
    public EquipmentSO upgradeFrom;
    public AdvancedMaterialSO upgradeMaterial;

    public bool Accepts(AdvancedMaterialSO material)
    {
        if (material == null || tier != EquipmentTier.Basic) return false;
        bool weapon = type == EquipmentType.Club || type == EquipmentType.Spear;
        return material.type == (weapon ? AdvancedMaterialType.Weapon : AdvancedMaterialType.Armor);
    }

}
