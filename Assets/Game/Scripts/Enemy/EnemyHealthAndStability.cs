using UnityEngine;
using UnityEngine.InputSystem;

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

    [SerializeField] private EnemyTargeting enemyTargeting;

    [SerializeField] private EnemyLootDropper lootDropper;

    private Color originalColor;
    private Coroutine flashCoroutine;
    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;
    public int CurrentStability => currentStability;
    public int MaxStability => maxStability;

    public bool IsDead { get; private set; }
    public bool IsKnockedDown { get; private set; }

    private IEnemyDeath enemyDeath;
    private IEnemyKnockdown enemyKnockdown;
    private void Awake()
    {
        enemyDeath = GetComponentInChildren<IEnemyDeath>();
        enemyKnockdown = GetComponentInChildren<IEnemyKnockdown>();
        
        if (lootDropper == null)
            lootDropper = GetComponent<EnemyLootDropper>();

        currentHp = maxHp;
        currentStability = maxStability;
        if (enemyTargeting == null)
            enemyTargeting = GetComponent<EnemyTargeting>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void TakeDamage(
    int damage,
    int stabilityDamage,
    CreatureIdentity attacker)
    {
        if (IsDead)
            return;

        // Tính lượng HP Damage thực tế.
        int actualHpDamage = Mathf.Min(
            Mathf.Max(0, damage),
            currentHp
        );

        // Không tiếp tục trừ Stability khi đã Knockdown.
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

        // Threat chỉ tính HP Damage thực tế.
        if (attacker != null)
            enemyTargeting?.RegisterThreat(attacker, actualHpDamage);

        // Nhận sát thương hợp lệ thì Neutral trở nên Aggressive.
        enemyTargeting?.BecomeAggressive();

        if (currentHp <= 0)
        {
            Die();
        }
        else if (currentStability <= 0 && !IsKnockedDown)
        {
            KnockDown();
        }
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        currentHp = 0;

        enemyColliderManager.DisableDetection();

        lootDropper?.DropLoot();

        Debug.Log($"{gameObject.name} died.");

        if (enemyDeath == null)
        {
            Debug.LogError($"{gameObject.name}: IEnemyDeath not found!");
            return;
        }

        enemyDeath.Die();
    }
    public void Kill()
    {
        if (IsDead)
            return;

        Die();
    }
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
    private void FlashDamage()
    {
        if (spriteRenderer == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(FlashDamageCoroutine());
    }

    private System.Collections.IEnumerator FlashDamageCoroutine()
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
}
