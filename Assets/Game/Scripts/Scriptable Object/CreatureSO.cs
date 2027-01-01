using UnityEngine;

[CreateAssetMenu(fileName = "New Creature", menuName = "Game/Creature")]
public class CreatureSO : ScriptableObject
{
    [Header("Creature Information")]
    public int _ID;
    public GameObject playerPrefab;
    public Sprite _icon;

    [Header("Summon Settings")]
    [Min(1)]
    [SerializeField] private int summonCost = 100;

    public int SummonCost => Mathf.Max(1, summonCost);
}
