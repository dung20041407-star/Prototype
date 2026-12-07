using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerStats : MonoBehaviour, ICreatureDamageable
{
    [SerializeField] EquipmentManager equipmentManager;
    [SerializeField] SaveSystem saveSystem;
    int baseHp = 1000;
    int baseHpDamage = 100;
    int baseStabilityDamage = 100;
    int baseDefense = 10;
    float baseAttackSpeed = 1;
    float baseMoveSpeed = 1;
    int summonCapacity = 0;

    int maxHp;
    int hpDamage;
    int stabilityDamage;
    int defense;
    float attackSpeed;
    float moveSpeed;

    int currentHp;

    public int BaseHp => baseHp;
    public int BaseHpDamage => baseHpDamage;
    public int BaseStabilityDamage => baseStabilityDamage;
    public int BaseDefense => baseDefense;
    public float BaseAttackSpeed => baseAttackSpeed;
    public float BaseMoveSpeed => baseMoveSpeed;

    public int HpDamage => hpDamage;
    public int StabilityDamage => stabilityDamage;
    public int MaxHp => maxHp;
    public int Defense => defense;
    public float AttackSpeed => attackSpeed;
    public float MoveSpeed => moveSpeed;
    public int SummonCapacity => summonCapacity;
    public int CurrentHp => currentHp;
    public float CurrentHpRatio =>
    maxHp > 0 ? (float)currentHp / maxHp : 0f;

    public event Action OnHPChanged;

    [Header("Testing Apply Damage(< or > to apply)")]
    [SerializeField] private int damage;
    [Header("Damage Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageColor = new Color(1f, 0.5f, 0.5f, 1f);
    [SerializeField] private float flashDuration = 0.2f;

    private Color originalColor;
    private Coroutine flashCoroutine;
    private void Awake()
    {
        RefreshStats(equipmentManager.GetEquippedItems());
        currentHp = maxHp;

        if (spriteRenderer == null)
        {
            CreatureIdentity identity = GetComponentInParent<CreatureIdentity>();

            if (identity != null)
                spriteRenderer = identity.GetComponentInChildren<SpriteRenderer>(true);
        }

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Update()
    {
        RefreshStats(equipmentManager.GetEquippedItems());

        if (Keyboard.current.commaKey.wasPressedThisFrame)
        {
            TakeDamage(damage, 0, null);
        }

    }
    void RefreshStats(List<EquipmentItem> equipments)
    {
        float hpPercent = 1f;

        if (maxHp > 0)
        {
            hpPercent = (float)currentHp / maxHp;
        }

        RecalculateStats(equipments);

        currentHp = Mathf.RoundToInt(maxHp * hpPercent);
    }

    void RecalculateStats(List<EquipmentItem> equipments)
    {
        ResetStatsToBaseStats();

        foreach (EquipmentItem item in equipments)
        {
            ApplyEquipment(item);
        }
        ApplyWeaponStateBonus();
    }
    void ResetStatsToBaseStats()
    {
        maxHp = baseHp;
        hpDamage = baseHpDamage;
        stabilityDamage = baseStabilityDamage;
        defense = baseDefense;
        attackSpeed = baseAttackSpeed;
        moveSpeed = baseMoveSpeed;
    }
    void ApplyEquipment(EquipmentItem item)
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
        maxHp += Mathf.RoundToInt(baseHp * item.data.HpPercent / 100f);

        hpDamage += Mathf.RoundToInt(baseHpDamage * item.data.DamagePercent / 100f);

        stabilityDamage += Mathf.RoundToInt(baseStabilityDamage * item.data.StabilityDamagePercent / 100f);

        defense += Mathf.RoundToInt(baseDefense * item.data.DefensePercent / 100f);

        attackSpeed += baseAttackSpeed * item.data.AttackSpeedPercent / 100f;

        moveSpeed += baseMoveSpeed * item.data.MoveSpeedPercent / 100f;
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
        if(amount <= 0) return;
        summonCapacity += amount;
    }
    public void TakeDamage(int damage, int stabilityDamage, CreatureIdentity attacker)
    {
        if (damage <= 0 || currentHp <= 0)
            return;

        FlashDamage();

        currentHp = Mathf.Max(0, currentHp - damage);

        OnHPChanged?.Invoke();

        SaveSystem.Instance.SavePlayerStats();

        if (currentHp <= 0)
        {
            Debug.Log("Player died!");
        }
    }
    private void FlashDamage()
    {
        if (spriteRenderer == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashDamageCoroutine());
    }

    private IEnumerator FlashDamageCoroutine()
    {
        float timer = 0f;

        spriteRenderer.color = damageColor;

        while (timer < flashDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / flashDuration);

            spriteRenderer.color = Color.Lerp(
                damageColor,
                originalColor,
                t
            );

            yield return null;
        }

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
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
        summonCapacity = data.summonCapacity;
    }

    public void RestoreHpRatio(float hpRatio)
    {
        RecalculateStats(equipmentManager.GetEquippedItems());

        currentHp = Mathf.RoundToInt(maxHp * hpRatio);
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

        OnHPChanged?.Invoke();
    }
    void ApplyWeaponStateBonus()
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
