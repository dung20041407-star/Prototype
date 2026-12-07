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
    Goblin,
    Skeleton,
    Wolf,
    Golem
}

public class CreatureIdentity : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private Faction faction;
    [SerializeField] private CreatureSpecies species;

    public Faction Faction => faction;
    public CreatureSpecies Species => species;

    public void SetFaction(Faction newFaction)
    {
        faction = newFaction;
    }
}
