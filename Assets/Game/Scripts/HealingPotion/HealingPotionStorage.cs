using System;
using UnityEngine;

public class HealingPotionStorage : MonoBehaviour
{
    [SerializeField] private HealingPotionSO data;
    [SerializeField] private HealingPotionSO mpData;
    public HealingPotionItem healingPotionItem;
    public HealingPotionItem MPPotionItem { get; private set; }
    public event Action OnPotionChanged;

    private void Awake()
    {
        healingPotionItem = new HealingPotionItem(data, 0);
        MPPotionItem = new HealingPotionItem(mpData, 0);
    }

    public HealingPotionItem GetPotion(bool mp) => mp ? MPPotionItem : healingPotionItem;

    public void AddPotion(int amount, bool mp = false)
    {
        GetPotion(mp).amount += amount;
        OnPotionChanged?.Invoke();
    }

    public HealingPotionItem RemovePotion(int amount, bool mp = false)
    {
        var stack = GetPotion(mp);
        if (stack.amount < amount || amount <= 0) return null;
        stack.amount -= amount;
        OnPotionChanged?.Invoke();
        return new HealingPotionItem(stack.data, amount);
    }

    public bool AtMaxCapacity(bool mp = false) => GetPotion(mp).amount >= 99;

    public void LoadFromSave(HealingPotionStorageSaveData data)
    {
        healingPotionItem.amount = data.amount;
        MPPotionItem.amount = data.mpAmount;
        OnPotionChanged?.Invoke();
    }
}
