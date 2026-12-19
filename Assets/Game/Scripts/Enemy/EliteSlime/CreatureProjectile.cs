using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class CreatureProjectile : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private Collider2D projectileCollider;

    [Header("Damage")]
    [SerializeField] private int damage = 20;
    [SerializeField] private int stabilityDamage = 0;

    [Header("Attack Strength")]
    [SerializeField]
    private CreatureAttackStrength attackStrength =
        CreatureAttackStrength.Light;

    [SerializeField, Min(0f)]
    private float knockbackSpeed = 5f;

    [Header("Target Filter")]
    [SerializeField] private LayerMask targetLayers;

    private Rigidbody2D rb;

    private CreatureIdentity ownerIdentity;
    private CreatureIdentity targetIdentity;
    private EnemyTargeting ownerTargeting;

    private bool isInitialized;
    private bool hasHit;

    // Vị trí Target tại thời điểm projectile được bắn.
    private float targetXAtLaunch;
    private float targetYAtLaunch;

    // Hướng di chuyển đến Target.
    private int horizontalDirection;
    private int verticalDirection;

    // Nếu Target gần như thẳng đứng thì kiểm tra trục Y.
    private bool useHorizontalLimit;

    public CreatureIdentity OwnerIdentity => ownerIdentity;
    public CreatureIdentity TargetIdentity => targetIdentity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (projectileCollider == null)
            projectileCollider = GetComponent<Collider2D>();

        if (projectileCollider != null)
        {
            projectileCollider.isTrigger = true;
            projectileCollider.enabled = true;
        }
    }

    public void Initialize(
        CreatureIdentity owner,
        CreatureIdentity target)
    {
        if (owner == null || target == null)
        {
            Debug.LogWarning(
                "CreatureProjectile: Owner or Target is null!",
                this
            );

            Destroy(gameObject);
            return;
        }

        ownerIdentity = owner;
        targetIdentity = target;

        ownerTargeting =
            ownerIdentity.GetComponentInParent<EnemyTargeting>();

        if (ownerTargeting == null)
        {
            ownerTargeting =
                ownerIdentity.GetComponentInChildren<EnemyTargeting>(true);
        }

        // Lưu tọa độ Target tại thời điểm bắn.
        Vector2 spawnPosition = transform.position;
        Vector2 targetPosition = target.TargetPosition;

        targetXAtLaunch = targetPosition.x;
        targetYAtLaunch = targetPosition.y;

        Vector2 direction = targetPosition - spawnPosition;

        useHorizontalLimit = Mathf.Abs(direction.x) > 0.0001f;

        horizontalDirection = direction.x > 0f ? 1 : -1;
        verticalDirection = direction.y > 0f ? 1 : -1;

        isInitialized = true;
    }

    private void FixedUpdate()
    {
        if (!isInitialized || hasHit)
            return;

        if (targetIdentity == null || ownerIdentity == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 currentPosition = rb.position;

        if (useHorizontalLimit)
        {
            // Target ở bên phải: hủy khi vượt qua targetX.
            if (horizontalDirection > 0 &&
                currentPosition.x >= targetXAtLaunch)
            {
                Destroy(gameObject);
                return;
            }

            // Target ở bên trái: hủy khi vượt qua targetX.
            if (horizontalDirection < 0 &&
                currentPosition.x <= targetXAtLaunch)
            {
                Destroy(gameObject);
                return;
            }
        }
        else
        {
            // Trường hợp projectile bay gần như thẳng đứng.
            if (verticalDirection > 0 &&
                currentPosition.y >= targetYAtLaunch)
            {
                Destroy(gameObject);
                return;
            }

            if (verticalDirection < 0 &&
                currentPosition.y <= targetYAtLaunch)
            {
                Destroy(gameObject);
                return;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitTarget(other);
    }

    private void TryHitTarget(Collider2D other)
    {
        if (!isInitialized || hasHit)
            return;

        if (ownerIdentity == null || targetIdentity == null)
            return;

        // Kiểm tra LayerMask.
        int targetLayerMask = 1 << other.gameObject.layer;

        if ((targetLayers.value & targetLayerMask) == 0)
            return;

        CreatureIdentity hitIdentity =
            other.GetComponentInParent<CreatureIdentity>();

        if (hitIdentity == null)
            return;

        // Chỉ gây sát thương cho đúng Target.
        if (hitIdentity != targetIdentity)
            return;

        bool attackerIsDeadly =
            ownerTargeting != null && ownerTargeting.IsDeadly;

        if (!CreatureCombatRules.CanDamage(
            ownerIdentity,
            hitIdentity,
            attackerIsDeadly))
        {
            return;
        }

        ICreatureDamageable damageable =
            FindDamageable(hitIdentity);

        if (damageable == null)
            return;

        hasHit = true;

        damageable.TakeDamage(
            damage,
            stabilityDamage,
            ownerIdentity
        );

        // Chỉ Heavy attack từ Wild Enemy mới knockback Player.
        if (ownerIdentity.Faction == Faction.Wild &&
            hitIdentity.Faction == Faction.Player &&
            attackStrength == CreatureAttackStrength.Heavy)
        {
            ApplyPlayerKnockback(hitIdentity);
        }

        Debug.Log(
            $"[CreatureProjectile] {ownerIdentity.name} hit " +
            $"{hitIdentity.name} | Damage: {damage} | " +
            $"Stability: {stabilityDamage} | " +
            $"Strength: {attackStrength}"
        );

        Destroy(gameObject);
    }

    private void ApplyPlayerKnockback(CreatureIdentity target)
    {
        ICreatureKnockbackable knockbackable =
            FindKnockbackable(target);

        if (knockbackable == null)
            return;

        Vector2 direction =
            target.OwnerPosition - ownerIdentity.OwnerPosition;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        knockbackable.ApplyKnockback(
            direction.normalized,
            knockbackSpeed
        );
    }

    private ICreatureDamageable FindDamageable(
        CreatureIdentity target)
    {
        MonoBehaviour[] components =
            target.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour component in components)
        {
            if (component is ICreatureDamageable damageable)
                return damageable;
        }

        return null;
    }

    private ICreatureKnockbackable FindKnockbackable(
        CreatureIdentity target)
    {
        MonoBehaviour[] components =
            target.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour component in components)
        {
            if (component is ICreatureKnockbackable knockbackable)
                return knockbackable;
        }

        return null;
    }
}