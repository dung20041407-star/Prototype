using UnityEngine;
using UnityEngine.InputSystem;

public class LevelSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;

    [Header("Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private int currentExp;
    [SerializeField] private int receivedExpAmount = 10000;

    [Header("Experience Config")]
    [SerializeField] private int expToNextLevel = 1000;
    [SerializeField] private float expMultiplier = 1.01f;

    [Header("Potential Point")]
    [SerializeField] private int potentialPoint;

    [Header("Summon Capacity Upgrade")]
    [SerializeField, Min(1)] private int summonCapacityCost = 1;

    // =========================================================
    // CURRENT STATS
    // =========================================================

    public int Level => level;

    public int CurrentExp => currentExp;

    public int ExpToNextLevel => expToNextLevel;

    public int PotentialPoint => potentialPoint;

    public int SummonCapacityCost =>
        Mathf.Max(1, summonCapacityCost);

    // =========================================================
    // PENDING UPGRADES
    // =========================================================

    private int pendingHpPoint;
    private int pendingDamagePoint;
    private int pendingSummonCapacityUpgrade;

    public int PendingHpPoint => pendingHpPoint;

    public int PendingDamagepoint => pendingDamagePoint;

    public int PendingSummonCapacityPoint =>
        GetPendingSummonCapacityCost();

    public bool IsUsingPotentialPoint =>
        pendingHpPoint > 0 ||
        pendingDamagePoint > 0 ||
        pendingSummonCapacityUpgrade > 0;

    public int AvailablePotentialPoint =>
        potentialPoint
        - pendingHpPoint
        - pendingDamagePoint
        - GetPendingSummonCapacityCost();

    // =========================================================
    // PREVIEW STATS
    // =========================================================

    public int PreviewHp =>
        playerStats.BaseHp + pendingHpPoint * 10;

    public int PreviewDamage =>
        playerStats.BaseHpDamage + pendingDamagePoint;

    public int PreviewSummonCapacity =>
        playerStats.SummonCapacity + pendingSummonCapacityUpgrade;

    public int PreviewSummonCapacityCost =>
        GetPendingSummonCapacityCost();

    // =========================================================
    // INPUT TEST
    // =========================================================

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            ReceiveExp(receivedExpAmount);
        }
    }

    // =========================================================
    // EXPERIENCE
    // =========================================================

    public void ReceiveExp(int exp)
    {
        if (exp <= 0)
            return;

        currentExp += exp;

        SaveSystem.Instance.SaveExperience();
    }

    // =========================================================
    // LEVEL UP
    // =========================================================

    public void LevelUp()
    {
        if (currentExp < expToNextLevel)
            return;

        currentExp -= expToNextLevel;

        level++;

        potentialPoint++;

        expToNextLevel = Mathf.RoundToInt(
            expToNextLevel * expMultiplier
        );

        Debug.Log(
            $"[LevelSystem] Level Up! " +
            $"Level: {level} | " +
            $"Potential Point: {potentialPoint}"
        );

        SaveSystem.Instance.SaveLevelUp();
    }

    // =========================================================
    // SUMMON CAPACITY COST
    // =========================================================

    private int GetPendingSummonCapacityCost()
    {
        return pendingSummonCapacityUpgrade * SummonCapacityCost;
    }

    // =========================================================
    // HP UPGRADE
    // =========================================================

    public void AddPendingHp()
    {
        if (AvailablePotentialPoint < 1)
            return;

        pendingHpPoint++;
    }

    public void RemovePendingHp()
    {
        if (pendingHpPoint <= 0)
            return;

        pendingHpPoint--;
    }

    // =========================================================
    // DAMAGE UPGRADE
    // =========================================================

    public void AddPendingDamage()
    {
        if (AvailablePotentialPoint < 1)
            return;

        pendingDamagePoint++;
    }

    public void RemovePendingDamage()
    {
        if (pendingDamagePoint <= 0)
            return;

        pendingDamagePoint--;
    }

    // =========================================================
    // SUMMON CAPACITY UPGRADE
    // =========================================================

    public void AddPendingSummonCapacity()
    {
        if (AvailablePotentialPoint < SummonCapacityCost)
            return;

        pendingSummonCapacityUpgrade++;
    }

    public void RemovePendingSummonCapacity()
    {
        if (pendingSummonCapacityUpgrade <= 0)
            return;

        pendingSummonCapacityUpgrade--;
    }

    // =========================================================
    // APPLY UPGRADES
    // =========================================================

    public void ApplyPendingUpgrades()
    {
        if (playerStats == null)
        {
            Debug.LogError("[LevelSystem] PlayerStats is missing.");
            return;
        }

        int totalCost =
            pendingHpPoint +
            pendingDamagePoint +
            GetPendingSummonCapacityCost();

        if (totalCost <= 0)
            return;

        if (potentialPoint < totalCost)
            return;

        // Upgrade HP.
        if (pendingHpPoint > 0)
        {
            playerStats.IncreaseMaxHp(
                pendingHpPoint * 10
            );
        }

        // Upgrade Damage.
        if (pendingDamagePoint > 0)
        {
            playerStats.IncreaseDamage(
                pendingDamagePoint
            );
        }

        // Upgrade Summon Capacity.
        if (pendingSummonCapacityUpgrade > 0)
        {
            playerStats.IncreaseSummonCapacity(
                pendingSummonCapacityUpgrade
            );
        }

        // Consume Potential Points.
        potentialPoint -= totalCost;

        Debug.Log(
            $"[LevelSystem] Upgrades applied. " +
            $"HP: +{pendingHpPoint * 10} | " +
            $"Damage: +{pendingDamagePoint} | " +
            $"SC: +{pendingSummonCapacityUpgrade} | " +
            $"Remaining PP: {potentialPoint}"
        );

        CancelPendingUpgrades();

        SaveSystem.Instance.SavePendingUpgrades();
    }

    // =========================================================
    // CANCEL UPGRADES
    // =========================================================

    public void CancelPendingUpgrades()
    {
        pendingHpPoint = 0;
        pendingDamagePoint = 0;
        pendingSummonCapacityUpgrade = 0;
    }

    // =========================================================
    // LOAD SAVE DATA
    // =========================================================

    public void LoadFromSave(PlayerSaveData data)
    {
        level = data.level;
        currentExp = data.currentExp;
        expToNextLevel = data.expToNextLevel;

        potentialPoint = data.potentialPoint;

        // Upgrade cost is currently configured in the Inspector.
        // Ignore the previous exponential cost stored in old saves.

        CancelPendingUpgrades();
    }
}
