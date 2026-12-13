using UnityEngine;

[CreateAssetMenu(fileName = "New Creature", menuName = "Game/Creature")]
public class CreatureSO : ScriptableObject
{
    public int _ID;
    public GameObject playerPrefab;
    public Sprite _icon;
}
