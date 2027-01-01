using System;
using UnityEngine;
using System.Collections;

public class EnemyHealthAndStability : MonoBehaviour, ICreatureDamageable
{
    [SerializeField] private EnemyColliderManager enemyColliderManager;

    [Header("Health")]
    [SerializeField] private int maxHp = 100;
    [SerializeField] private int currentHp;

    [Header("Stability")]
    [SerializeField] private int maxStability = 100;
    [SerializeField] private int currentStability;

    [Header("Damage Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageColor = new Color(1f, 0.5f, 0.5f, 1f);
    [SerializeField] private float flashDuration = 0.2f;

    [Header("References")]
    [SerializeField] private EnemyTargeting enemyTargeting;
    [SerializeField] private EnemyLootDropper lootDropper;

    private PackMember packMember;

    private Color originalColor;
    private Coroutine flashCoroutine;
    private Coroutine healingCoroutine;

    public event Action<EnemyHealthAndStability> OnHealingCompleted;
    public event Action<EnemyHealthAndStability> OnDied;

    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;
    public int CurrentStability => currentStability;
    public int MaxStability => maxStability;

    public bool IsDead { get; private set; }
    public bool IsKnockedDown { get; private set; }
    public bool IsCaptured { get; private set; }

    private IEnemyDeath enemyDeath;
    private IEnemyKnockdown enemyKnockdown;

    // =========================
    // UNITY LIFECYCLE
    // =========================

    private void Awake()
    {
        enemyDeath = GetComponentInChildren<IEnemyDeath>();
        enemyKnockdown = GetComponentInChildren<IEnemyKnockdown>();

        if (lootDropper == null)
            lootDropper = GetComponent<EnemyLootDropper>();

        if (enemyTargeting == null)
            enemyTargeting = GetComponent<EnemyTargeting>();

        if (packMember == null)
            packMember = GetComponent<PackMember>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        currentHp = maxHp;
        // Roll once per spawn, before a summon restores its saved HP.
        int variation = maxHp / 5;
        maxStability = UnityEngine.Random.Range(maxHp - variation, maxHp + variation + 1);
        currentStability = maxStability;

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    // =========================
    // HEALTH INITIALIZATION
    // =========================

    public void InitializeCurrentHp(int hp)
    {
        if (IsDead || IsCaptured)
            return;

        currentHp = Mathf.Clamp(hp, 1, maxHp);
    }

    // =========================
    // DAMAGE
    // =========================

    public void TakeDamage(
        int damage,
        int stabilityDamage,
        CreatureIdentity attacker)
    {
        if (IsDead || IsCaptured)
            return;

        int actualHpDamage = Mathf.Min(
            Mathf.Max(0, damage),
            currentHp
        );

        int actualStabilityDamage = IsKnockedDown
            ? 0
            : Mathf.Min(
                Mathf.Max(0, stabilityDamage),
                currentStability
            );

        if (actualHpDamage <= 0 && actualStabilityDamage <= 0)
            return;

        FlashDamage();

        currentHp -= actualHpDamage;
        currentStability -= actualStabilityDamage;

        // Register threat for the creature that was attacked.
        if (attacker != null)
        {
            enemyTargeting?.RegisterThreat(
                attacker,
                actualHpDamage
            );
        }

        // The attacked creature becomes aggressive.
        enemyTargeting?.BecomeAggressive();

        // Notify every member belonging to the same Pack.
        NotifyPackMembers();

        // Handle death or knockdown after notifying the Pack.
        if (currentHp <= 0)
        {
            Die();
        }
        else if (currentStability <= 0 && !IsKnockedDown)
        {
            KnockDown();
        }
    }

    private void NotifyPackMembers()
    {
        if (packMember == null)
            return;

        PackAnchor assignedPack = packMember.AssignedPack;

        if (assignedPack == null)
            return;

        assignedPack.NotifyPackAttacked();
    }

    // =========================
    // DEATH
    // =========================

    private void Die()
    {
        if (IsDead || IsCaptured)
            return;

        IsDead = true;
        currentHp = 0;

        enemyColliderManager.DisableDetection();

        lootDropper?.DropLoot();

        Debug.Log($"{gameObject.name} died.");

        OnDied?.Invoke(this);

        if (enemyDeath == null)
        {
            Debug.LogError($"{gameObject.name}: IEnemyDeath not found!");
            return;
        }

        enemyDeath.Die();
    }

    public void Kill()
    {
        if (IsDead || IsCaptured)
            return;

        Die();
    }

    // =========================
    // CAPTURE
    // =========================

    public void Capture()
    {
        if (IsDead || IsCaptured || !IsKnockedDown)
            return;

        IsCaptured = true;

        enemyColliderManager.DisableDetection();

        Debug.Log($"{gameObject.name} was captured.");

        Destroy(gameObject);
    }

    // =========================
    // KNOCKDOWN
    // =========================

    private void KnockDown()
    {
        IsKnockedDown = true;

        enemyColliderManager.DisableDetection();

        Debug.Log($"{gameObject.name} was knocked down.");

        if (enemyKnockdown == null)
        {
            Debug.LogError($"{gameObject.name}: IEnemyKnockdown not found!");
            return;
        }

        enemyKnockdown.KnockDown();
    }

    // =========================
    // DAMAGE FLASH
    // =========================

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

    // =========================
    // HEALING
    // =========================

    public bool Heal()
    {
        if (IsDead || IsCaptured)
            return false;

        if (currentHp >= maxHp)
            return false;

        if (healingCoroutine != null)
            return false;

        int instantHeal = Mathf.RoundToInt(maxHp * 0.4f);

        currentHp = Mathf.Min(
            currentHp + instantHeal,
            maxHp
        );

        healingCoroutine = StartCoroutine(HealOverTime());

        return true;
    }

    private IEnumerator HealOverTime()
    {
        float duration = 20f;
        float totalHeal = maxHp * 0.4f;

        float elapsedTime = 0f;
        float healedAmount = 0f;

        while (elapsedTime < duration)
        {
            if (IsDead || IsCaptured)
            {
                healingCoroutine = null;
                yield break;
            }

            elapsedTime += Time.deltaTime;

            float targetHeal = totalHeal * Mathf.Clamp01(
                elapsedTime / duration
            );

            int healAmount = Mathf.RoundToInt(
                targetHeal - healedAmount
            );

            if (healAmount > 0)
            {
                currentHp = Mathf.Min(
                    currentHp + healAmount,
                    maxHp
                );

                healedAmount = targetHeal;
            }

            yield return null;
        }

        healingCoroutine = null;

        OnHealingCompleted?.Invoke(this);
    }
}
