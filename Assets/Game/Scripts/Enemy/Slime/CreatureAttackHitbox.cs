using System.Collections.Generic;
using UnityEngine;

public class CreatureAttackHitbox : MonoBehaviour
{
    [Header("Hitbox")]
    [SerializeField] private Collider2D hitboxCollider;

    [Header("Damage")]
    [SerializeField] private int damage = 20;
    [SerializeField] private int stabilityDamage = 0;

    [Header("Target Filter")]
    [SerializeField] private LayerMask targetLayers;

    private CreatureIdentity attackerIdentity;
    private EnemyTargeting attackerTargeting;

    private readonly HashSet<CreatureIdentity> hitTargets = new();

    private bool isActive;

    private void Awake()
    {
        if (hitboxCollider == null)
            hitboxCollider = GetComponent<Collider2D>();

        attackerIdentity = GetComponentInParent<CreatureIdentity>();
        attackerTargeting = GetComponentInParent<EnemyTargeting>();

        if (hitboxCollider == null)
            return;

        hitboxCollider.isTrigger = true;
        hitboxCollider.enabled = false;
    }
    public void EnableHitbox()
    {
        if (hitboxCollider == null || attackerIdentity == null)
            return;

        hitTargets.Clear();

        isActive = true;
        hitboxCollider.enabled = true;
    }
    public void DisableHitbox()
    {
        isActive = false;

        if (hitboxCollider != null)
            hitboxCollider.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitTarget(other);
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitTarget(other);
    }
    private void TryHitTarget(Collider2D other)
    {
        if (!isActive || attackerIdentity == null)
            return;

        int targetLayerMask = 1 << other.gameObject.layer;

        if ((targetLayers.value & targetLayerMask) == 0)
            return;

        CreatureIdentity targetIdentity = other.GetComponentInParent<CreatureIdentity>();

        if (targetIdentity == null)
            return;

        bool attackerIsDeadly = attackerTargeting != null && attackerTargeting.IsDeadly;

        if (!CreatureCombatRules.CanDamage(
            attackerIdentity,
            targetIdentity,
            attackerIsDeadly))
        {
            return;
        }

        ICreatureDamageable damageable = FindDamageable(targetIdentity);

        if (damageable == null)
            return;

        if (!hitTargets.Add(targetIdentity))
            return;

        damageable.TakeDamage(
            damage,
            stabilityDamage,
            attackerIdentity
        );
    }
    private ICreatureDamageable FindDamageable(CreatureIdentity targetIdentity)
    {
        MonoBehaviour[] components =
            targetIdentity.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour component in components)
        {
            if (component is ICreatureDamageable damageable)
                return damageable;
        }

        return null;
    }
}
