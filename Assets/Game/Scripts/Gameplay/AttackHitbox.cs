using System.Collections.Generic;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private Collider2D hitbox;
    [SerializeField] private CreatureIdentity attackerIdentity;
    [SerializeField] private EnemyTargeting attackerTargeting;

    private readonly HashSet<CreatureIdentity> hitTargets = new();

    private WeaponHandState weaponState;

    private int damage;
    private int stabilityDamage;

    private int combatTargetLayer;

    private void Awake()
    {
        hitbox.enabled = false;

        if (attackerIdentity == null)
            attackerIdentity = GetComponentInParent<CreatureIdentity>();

        if (attackerTargeting == null)
            attackerTargeting = GetComponentInParent<EnemyTargeting>();

        combatTargetLayer = LayerMask.NameToLayer("CombatTarget");

        if (combatTargetLayer == -1)
            Debug.LogError("CombatTarget layer not found!", this);

        if (attackerIdentity == null)
            Debug.LogError("Attacker CreatureIdentity not found!", this);
    }

    public void StartAttack(
        int damage,
        int stabilityDamage,
        WeaponHandState weaponState)
    {
        this.damage = damage;
        this.stabilityDamage = stabilityDamage;
        this.weaponState = weaponState;

        hitTargets.Clear();
        hitbox.enabled = true;
    }

    public void EndAttack()
    {
        hitbox.enabled = false;
        hitTargets.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hitbox.enabled)
            return;

        if (other.gameObject.layer != combatTargetLayer)
            return;

        if (attackerIdentity == null)
            return;

        CreatureIdentity targetIdentity =
            other.GetComponentInParent<CreatureIdentity>();

        if (targetIdentity == null)
            return;

        if (targetIdentity == attackerIdentity)
            return;

        bool attackerIsDeadly =
            attackerTargeting != null && attackerTargeting.IsDeadly;

        if (!CreatureCombatRules.CanDamage(
            attackerIdentity,
            targetIdentity,
            attackerIsDeadly))
        {
            return;
        }

        ICreatureDamageable damageable =
            targetIdentity.GetComponent(typeof(ICreatureDamageable))
            as ICreatureDamageable;

        if (damageable == null)
        {
            Debug.LogWarning(
                $"{targetIdentity.name}: ICreatureDamageable not found!",
                targetIdentity
            );
            return;
        }

        if (!hitTargets.Add(targetIdentity))
            return;

        damageable.TakeDamage(
            damage,
            stabilityDamage,
            attackerIdentity
        );

        if (CombatEffectManager.Instance != null)
        {
            switch (weaponState)
            {
                case WeaponHandState.Blunt:
                    CombatEffectManager.Instance.HeavyAttack();
                    break;

                case WeaponHandState.Sharp:
                    CombatEffectManager.Instance.LightAttack();
                    break;
            }
        }

        Debug.Log(
            $"[AttackHitbox] {attackerIdentity.name} hit {targetIdentity.name} | " +
            $"Damage: {damage} | Stability: {stabilityDamage}"
        );
    }
}