using UnityEngine;
using UnityEngine.InputSystem;

public class LevelSystem : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    [Header("Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private int currentExp;
    [SerializeField] private int receivedExpAmount = 10000;

    [Header("Config")]
    [SerializeField] private int expToNextLevel = 1000;
    private float expMultiplier = 1.01f;
    [Header("Potential Point")]
    [SerializeField] private int potentialPoint;
    [SerializeField] private int summonCapacityCost = 1;
    public int PotentialPoint => potentialPoint;
    public int SummonCapacityCost => summonCapacityCost;
    private int summonCapacityCostMultiplier = 5;

    public int Level => level;
    public int CurrentExp => currentExp;
    public int ExpToNextLevel => expToNextLevel;

    [Header("Pending Upgrade")]
    private int pendingHpPoint;
    private int pendingDamagePoint;
    private int pendingSummonCapacityUpgrade;
    public int PendingHpPoint => pendingHpPoint;
    public int PendingDamagepoint => pendingDamagePoint;
    public int PendingSummonCapacityPoint => GetPendingSummonCapacityCost();
    public bool IsUsingPotentialPoint => pendingHpPoint != 0 ||pendingDamagePoint != 0 ||pendingSummonCapacityUpgrade != 0;
    public int AvailablePotentialPoint => potentialPoint - pendingHpPoint - pendingDamagePoint - GetPendingSummonCapacityCost();

    public int PreviewHp => playerStats.BaseHp + pendingHpPoint * 10;
    public int PreviewDamage => playerStats.BaseHpDamage + pendingDamagePoint;
    public int PreviewSummonCapacity => playerStats.SummonCapacity + pendingSummonCapacityUpgrade;

    public int PreviewSummonCapacityCost => GetPendingSummonCapacityCost();

    void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            ReceiveExp(receivedExpAmount);
        }
    }
    private int GetPendingSummonCapacityCost()
    {
        int totalCost = 0;
        int cost = summonCapacityCost;

        for (int i = 0; i < pendingSummonCapacityUpgrade; i++)
        {
            totalCost += cost;
            cost *= summonCapacityCostMultiplier;
        }

        return totalCost;
    }
    public void LevelUp()
    {
        if (currentExp < expToNextLevel)
            return;
        
        currentExp -= expToNextLevel;

        level++;

        potentialPoint++;

        expToNextLevel = Mathf.RoundToInt(expToNextLevel * expMultiplier);

        Debug.Log($"Level up! Current level: {level}");

        SaveSystem.Instance.SaveLevelUp();
    }

    public void LoadFromSave(PlayerSaveData data)
    {
        level = data.level;
        currentExp = data.currentExp;
        expToNextLevel = data.expToNextLevel;

        potentialPoint = data.potentialPoint;
        summonCapacityCost = data.summonCapacityCost;

        CancelPendingUpgrades();
    }

    public void ReceiveExp(int exp)
    {
        currentExp += exp;
        SaveSystem.Instance.SaveExperience();
    }
    public void AddPendingHp()
    {
        if (AvailablePotentialPoint <= 0)
            return;

        pendingHpPoint++;
    }

    public void RemovePendingHp()
    {
        if (pendingHpPoint <= 0)
            return;

        pendingHpPoint--;
    }

    public void AddPendingDamage()
    {
        if (AvailablePotentialPoint <= 0)
            return;

        pendingDamagePoint++;
    }

    public void RemovePendingDamage()
    {
        if (pendingDamagePoint <= 0)
            return;

        pendingDamagePoint--;
    }

    public void AddPendingSummonCapacity()
    {
        int nextCost = summonCapacityCost;

        for (int i = 0; i < pendingSummonCapacityUpgrade; i++)
        {
            nextCost *= summonCapacityCostMultiplier;
        }

        if (AvailablePotentialPoint < nextCost)
            return;

        pendingSummonCapacityUpgrade++;
    }

    public void RemovePendingSummonCapacity()
    {
        if (pendingSummonCapacityUpgrade <= 0)
            return;

        pendingSummonCapacityUpgrade--;
    }
    public void ApplyPendingUpgrades()
    {
        int totalCost = pendingHpPoint + pendingDamagePoint + GetPendingSummonCapacityCost();

        if (totalCost <= 0)
            return;

        if (potentialPoint < totalCost)
            return;

        if (pendingHpPoint > 0)
        {
            playerStats.IncreaseMaxHp(pendingHpPoint * 10);
        }

        if (pendingDamagePoint > 0)
        {
            playerStats.IncreaseDamage(pendingDamagePoint);
        }

        for (int i = 0; i < pendingSummonCapacityUpgrade; i++)
        {
            playerStats.IncreaseSummonCapacity(1);
            summonCapacityCost *= summonCapacityCostMultiplier;
        }

        potentialPoint -= totalCost;

        CancelPendingUpgrades();

        SaveSystem.Instance.SavePendingUpgrades();
    }

    public void CancelPendingUpgrades()
    {
        pendingHpPoint = 0;
        pendingDamagePoint = 0;
        pendingSummonCapacityUpgrade = 0;
    }
}
