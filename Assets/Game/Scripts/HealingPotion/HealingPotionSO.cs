using UnityEngine;
[CreateAssetMenu(menuName = "Items/Healing Potion")]
public class HealingPotionSO : ItemBaseSO
{
    [SerializeField] private bool restoresMP;
    public bool RestoresMP => restoresMP;
}
