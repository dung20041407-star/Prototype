using System.Collections.Generic;
using UnityEngine;

public class CreatureAttackHitbox : MonoBehaviour
{
    [Header("Hitbox")]
    [SerializeField] private Collider2D hitboxCollider;

    [Header("Damage")]
    [SerializeField] private int damage = 20;
    [SerializeField] private int stabilityDamage = 0;

    [Header("Attack Strength")]
    [SerializeField] private CreatureAttackStrength attackStrength = CreatureAttackStrength.Light;
    [SerializeField, Min(0f)] private float knockbackSpeed = 5f;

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

        // Damage is always applied through the existing damage interface.
        damageable.TakeDamage(
            damage,
            stabilityDamage,
            attackerIdentity
        );

        // Only a heavy attack from a Wild enemy can knock back the Player.
        // Enemy targets still receive damage/stability damage only.
        if (attackerIdentity.Faction == Faction.Wild &&
            targetIdentity.Faction == Faction.Player &&
            attackStrength == CreatureAttackStrength.Heavy)
        {
            ApplyPlayerKnockback(targetIdentity);
        }
    }

    private void ApplyPlayerKnockback(CreatureIdentity targetIdentity)
    {
        ICreatureKnockbackable knockbackable = FindKnockbackable(targetIdentity);

        if (knockbackable == null)
            return;

        Vector2 direction = targetIdentity.OwnerPosition - attackerIdentity.OwnerPosition;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        knockbackable.ApplyKnockback(direction.normalized, knockbackSpeed);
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

    private ICreatureKnockbackable FindKnockbackable(CreatureIdentity targetIdentity)
    {
        MonoBehaviour[] components =
            targetIdentity.GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour component in components)
        {
            if (component is ICreatureKnockbackable knockbackable)
                return knockbackable;
        }

        return null;
    }
}

