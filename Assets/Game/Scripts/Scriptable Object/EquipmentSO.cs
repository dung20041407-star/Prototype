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
    Gauntlets,
    Boots
}
[CreateAssetMenu(menuName = "Items/Equipment")]
public class EquipmentSO : ItemBaseSO
{
    public EquipmentTier tier;
    public EquipmentType type;
    public List<EquipmentEffectSO> effects;

    [Header("Upgrade recipe (Advanced only)")]
    public EquipmentSO upgradeFrom;
    public AdvancedMaterialSO upgradeMaterial;

    [Header("Stats")]
    public int maxDurability;

    public bool Accepts(AdvancedMaterialSO material)
    {
        if (material == null || tier != EquipmentTier.Basic) return false;
        bool weapon = type == EquipmentType.Club || type == EquipmentType.Spear;
        return material.type == (weapon ? AdvancedMaterialType.Weapon : AdvancedMaterialType.Armor);
    }

    public int HpPercent;
    public int DamagePercent;
    public int StabilityDamagePercent;
    public int DefensePercent;
    public float AttackSpeedPercent;
    public float MoveSpeedPercent;
}
