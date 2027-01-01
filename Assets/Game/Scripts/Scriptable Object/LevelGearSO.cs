using UnityEngine;

[CreateAssetMenu(menuName = "Items/Level Gear")]
public sealed class LevelGearSO : GearDefinition
{
    [Min(1)] public int level = 1;
    [Tooltip("Leave empty at the final level. The next level's cost is paid on upgrade.")]
    public LevelGearSO nextLevel;

    public bool CanAdvance => nextLevel != null && nextLevel.type == type &&
        nextLevel.level == level + 1 && nextLevel.maxDurability > maxDurability;
}
