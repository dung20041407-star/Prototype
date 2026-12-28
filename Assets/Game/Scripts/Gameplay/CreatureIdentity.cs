using UnityEngine;

public enum Faction
{
    Wild,
    Player
}

public enum CreatureSpecies
{
    None,
    Slime,
    EliteSlime,
    Goblin,
    Skeleton,
    Wolf,
    Golem,
    CrystalBoar
}

public class CreatureIdentity : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private Faction faction;
    [SerializeField] private CreatureSpecies species;

    [Header("Reference Points")]
    [SerializeField] private Transform ownerPoint;
    [SerializeField] private Transform targetPoint;

    public Faction Faction => faction;
    public CreatureSpecies Species => species;

    public Transform OwnerPoint =>
        ownerPoint != null ? ownerPoint : transform;

    public Vector2 OwnerPosition => OwnerPoint.position;

    public Transform TargetPoint =>
        targetPoint != null ? targetPoint : transform;

    public Vector2 TargetPosition => TargetPoint.position;

    public void SetFaction(Faction newFaction)
    {
        faction = newFaction;
    }
}
