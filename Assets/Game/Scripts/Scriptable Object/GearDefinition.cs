public abstract class GearDefinition : ItemBaseSO
{
    public EquipmentType type;

    [UnityEngine.Header("Appearance")]
    public EquipmentAnimationSet animationSet;
    public UnityEngine.Color overlayTint = UnityEngine.Color.white;

    [UnityEngine.Header("Stats")]
    public int maxDurability;

    public int HpPercent;
    public int DamagePercent;
    public int StabilityDamagePercent;
    public int DefensePercent;
    public float AttackSpeedPercent;
    public float MoveSpeedPercent;
}
