using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerStats : MonoBehaviour, ICreatureDamageable, ICreatureKnockbackable
{
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private Movement movement;

    private int baseHp = 1000;
    private int baseHpDamage = 100;
    private int baseStabilityDamage = 100;
    private int baseDefense = 10;
    private float baseAttackSpeed = 1f;
    private float baseMoveSpeed = 1f;
    public const int StartingMP = 1000;
    private int summonCapacity = StartingMP;

    private int maxHp;
    private int hpDamage;
    private int stabilityDamage;
    private int defense;
    private float attackSpeed;
    private float moveSpeed;
    private int currentHp;
    private readonly SlimeCoreEffectSO.Regeneration slimeRegen = new();
    private float slimeHpPercent;

    public int BaseHp => baseHp;
    public int BaseHpDamage => baseHpDamage;
    public int BaseStabilityDamage => baseStabilityDamage;
    public int BaseDefense => baseDefense;
    public float BaseAttackSpeed => baseAttackSpeed;
    public float BaseMoveSpeed => baseMoveSpeed;

    private RageMode rageMode;
    private bool IsRaging => rageMode && rageMode.IsEmpowered;

    public int HpDamage => IsRaging ? hpDamage * 2 : hpDamage;
    public int StabilityDamage => stabilityDamage;
    public int MaxHp => maxHp;
    public int Defense => defense;
    public float AttackSpeed => IsRaging ? attackSpeed * 1.2f : attackSpeed;
    public float MoveSpeed => moveSpeed;
    private SummonedCreatureManager summons;
    public int SummonCapacity => summonCapacity;
    public int CurrentMP
    {
        get
        {
            if (!summons && movement)
                summons = movement.GetComponent<SummonedCreatureManager>();
            return summons ? summons.AvailableSummonCapacity : summonCapacity - SpentMP;
        }
    }
    public int SpentMP { get; private set; }

    public void SpendRageMP(int amount)
    {
        int cost = Mathf.Min(amount, CurrentMP);
        if (cost <= 0) return;
        SpentMP += cost;
        SaveSystem.Instance.SavePlayerStats();
    }

    public void SpendMPOnSummonDeath(int amount)
    {
        SpentMP = Mathf.Clamp(SpentMP + amount, 0, summonCapacity);
    }
    public int CurrentHp => currentHp;
    public float CurrentHpRatio => maxHp > 0 ? (float)currentHp / maxHp : 0f;

    public event Action OnHPChanged;

    [Header("Testing Apply Damage (< or > to apply)")]
    [SerializeField] private int damage;

    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (movement == null)
            movement = GetComponent<Movement>();

        if (movement == null)
            movement = GetComponentInParent<Movement>();

        if (movement == null)
            movement = GetComponentInChildren<Movement>();

        if (movement) rageMode = movement.GetComponentInChildren<RageMode>(true);

        RefreshStats(equipmentManager.GetEquippedItems());
        currentHp = maxHp;
    }

    private void Update()
    {
        RefreshStats(equipmentManager.GetEquippedItems());

        int recovered = slimeRegen.Tick(Time.deltaTime, baseHp, maxHp, currentHp, slimeHpPercent);
        if (recovered > 0)
        {
            currentHp += recovered;
            OnHPChanged?.Invoke();
            SaveSystem.Instance.SavePlayerStats();
        }

        if (Keyboard.current != null && Keyboard.current.commaKey.wasPressedThisFrame)
        {
            TakeDamage(damage, 0, null);
        }
    }

    private void RefreshStats(List<EquipmentItem> equipments)
    {
        float hpPercent = 1f;

        if (maxHp > 0)
            hpPercent = (float)currentHp / maxHp;

        RecalculateStats(equipments);
        currentHp = Mathf.RoundToInt(maxHp * hpPercent);
    }

    private void RecalculateStats(List<EquipmentItem> equipments)
    {
        ResetStatsToBaseStats();

        foreach (EquipmentItem item in equipments)
            ApplyEquipment(item);

        ApplyWeaponStateBonus();
    }

    private void ResetStatsToBaseStats()
    {
        slimeHpPercent = 0f;
        maxHp = baseHp;
        hpDamage = baseHpDamage;
        stabilityDamage = baseStabilityDamage;
        defense = baseDefense;
        attackSpeed = baseAttackSpeed;
        moveSpeed = baseMoveSpeed;
    }

    private void ApplyEquipment(EquipmentItem item)
    {
        if (item == null || item.data == null)
            return;

        if (item.data.type == EquipmentType.Spear)
        {
            if (equipmentManager.currentWeaponState != WeaponHandState.Sharp)
                return;
        }

        if (item.data.type == EquipmentType.Club)
        {
            if (equipmentManager.currentWeaponState != WeaponHandState.Blunt)
                return;
        }

        if (item.data is EquipmentSO gear && gear.tier == EquipmentTier.Advanced && item.durability > 0 && gear.effects != null)
        {
            foreach (var effect in gear.effects)
                if (effect is SlimeCoreEffectSO slime)
                    slimeHpPercent += slime.baseHpPercentPerSecond;
        }

        // Scale only this item's bonuses, before rounding integer stats.
        float effectiveness = item.durability > 0 ? 1f : 0.1f;
        maxHp += Mathf.RoundToInt(baseHp * item.data.HpPercent * effectiveness / 100f);
        hpDamage += Mathf.RoundToInt(baseHpDamage * item.data.DamagePercent * effectiveness / 100f);
        stabilityDamage += Mathf.RoundToInt(baseStabilityDamage * item.data.StabilityDamagePercent * effectiveness / 100f);
        defense += Mathf.RoundToInt(baseDefense * item.data.DefensePercent * effectiveness / 100f);
        attackSpeed += baseAttackSpeed * item.data.AttackSpeedPercent * effectiveness / 100f;
        moveSpeed += baseMoveSpeed * item.data.MoveSpeedPercent * effectiveness / 100f;
    }

    public void IncreaseMaxHp(int amount)
    {
        baseHp += amount;
    }

    public void IncreaseDamage(int amount)
    {
        baseHpDamage += amount;
        baseStabilityDamage += amount;
    }

    public void IncreaseSummonCapacity(int amount)
    {
        if (amount <= 0)
            return;

        int current = CurrentMP;
        float ratio = (float)current / summonCapacity;
        summonCapacity += amount;

        // Preserve the available MP ratio without changing any summon's refund.
        int target = Mathf.RoundToInt(summonCapacity * ratio);
        SpentMP += amount - (target - current);
    }

    public void TakeDamage(int damage, int stabilityDamage, CreatureIdentity attacker)
    {
        // The first hit has already been applied before KnockbackState starts.
        // Further hits are ignored until the knockback animation finishes.
        if (movement != null && (movement.IsPoweringUp || movement.IsKnockbacking))
            return;

        if (damage <= 0 || currentHp <= 0)
            return;

        int finalDamage = Mathf.Max(1, damage - defense);
        currentHp = Mathf.Max(0, currentHp - finalDamage);

        // This hit uses the old defense. Broken gear affects subsequent hits.
        bool worn = attacker != null && attacker.Faction == Faction.Wild &&
                    equipmentManager.ApplyDurabilityLoss(finalDamage / 10);
        if (worn)
        {
            bool survived = currentHp > 0;
            RefreshStats(equipmentManager.GetEquippedItems());
            if (survived) currentHp = Mathf.Max(1, currentHp);
        }

        OnHPChanged?.Invoke();
        SaveSystem.Instance.SavePlayerStats(saveDurability: worn);

        if (currentHp <= 0)
            Debug.Log("Player died!");
    }

    public void ApplyKnockback(Vector2 direction, float speed)
    {
        if (currentHp <= 0 || movement == null)
            return;

        if (movement.IsPoweringUp || movement.IsKnockbacking)
            return;

        movement.StartKnockback(direction, speed);
    }

    private bool restoringMP;
    public bool CanRestoreMP => SpentMP > 0 && !restoringMP;

    public void RestoreMPOverTime()
    {
        if (CanRestoreMP) StartCoroutine(RecoverMP());
    }

    private IEnumerator RecoverMP()
    {
        restoringMP = true;
        const int seconds = 20;
        int total = summonCapacity / 2;
        float start = Time.time;
        int applied = 0;
        for (int tick = 1; tick <= seconds && SpentMP > 0; tick++)
        {
            while (Time.time - start < tick) yield return null;
            int target = total * tick / seconds;
            // Only restore spent MP. Living creatures retain their reservation.
            SpentMP = Mathf.Max(0, SpentMP - (target - applied));
            applied = target;
            SaveSystem.Instance.SavePlayerStats();
        }
        restoringMP = false;
    }

    public void Heal()
    {
        int instantHeal = Mathf.RoundToInt(baseHp * 0.4f);

        currentHp = Mathf.Min(currentHp + instantHeal, maxHp);
        OnHPChanged?.Invoke();
        SaveSystem.Instance.SavePlayerStats();

        StartCoroutine(HealOverTime());
    }

    private IEnumerator HealOverTime()
    {
        float duration = 20f;
        float totalHeal = baseHp * 0.4f;
        float elapsedTime = 0f;
        float healedAmount = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float targetHeal = totalHeal * Mathf.Clamp01(elapsedTime / duration);
            int healAmount = Mathf.RoundToInt(targetHeal - healedAmount);

            if (healAmount > 0)
            {
                int previousHp = currentHp;
                currentHp = Mathf.Min(currentHp + healAmount, maxHp);
                healedAmount = targetHeal;

                if (currentHp != previousHp)
                    OnHPChanged?.Invoke();
            }

            yield return null;
        }

        SaveSystem.Instance.SavePlayerStats();
    }

    public void LoadFromSave(PlayerSaveData data)
    {
        baseHp = data.baseHp;
        baseHpDamage = data.baseHpDamage;
        baseStabilityDamage = data.baseStabilityDamage;
        baseDefense = data.baseDefense;
        baseAttackSpeed = data.baseAttackSpeed;
        baseMoveSpeed = data.baseMoveSpeed;
        summonCapacity = Mathf.Max(StartingMP, data.summonCapacity);
        SpentMP = Mathf.Clamp(data.spentMP, 0, summonCapacity);
    }

    public void RestoreHpRatio(float hpRatio)
    {
        RecalculateStats(equipmentManager.GetEquippedItems());

        currentHp = Mathf.RoundToInt(maxHp * hpRatio);
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
        OnHPChanged?.Invoke();
    }

    private void ApplyWeaponStateBonus()
    {
        if (equipmentManager.currentWeaponState == WeaponHandState.Blunt)
        {
            stabilityDamage = Mathf.RoundToInt(stabilityDamage * 1.2f);
        }
        else if (equipmentManager.currentWeaponState == WeaponHandState.Sharp)
        {
            hpDamage = Mathf.RoundToInt(hpDamage * 1.2f);
        }
    }
}

