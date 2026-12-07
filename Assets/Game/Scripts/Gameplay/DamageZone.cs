using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private CreatureIdentity ownerIdentity;

    private readonly HashSet<EnemyHealthAndStability> enemiesInside = new();

    private int combatTargetLayer;

    private void Awake()
    {
        if (ownerIdentity == null)
            ownerIdentity = GetComponentInParent<CreatureIdentity>();

        combatTargetLayer = LayerMask.NameToLayer("CombatTarget");

        if (combatTargetLayer == -1)
            Debug.LogError("CombatTarget layer not found!");
    }

    private void OnDisable()
    {
        enemiesInside.Clear();
    }

    public bool HasEnemy
    {
        get
        {
            enemiesInside.RemoveWhere(enemy => !IsValidTarget(enemy));

            return enemiesInside.Count > 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != combatTargetLayer)
            return;

        if (ownerIdentity == null)
            return;

        CreatureIdentity targetIdentity =
            other.GetComponentInParent<CreatureIdentity>();

        if (targetIdentity == null || targetIdentity == ownerIdentity)
            return;

        if (!CreatureCombatRules.CanTarget(
            ownerIdentity,
            targetIdentity,
            false))
            return;

        EnemyHealthAndStability enemy =
            targetIdentity.GetComponent<EnemyHealthAndStability>();

        if (enemy != null && enemiesInside.Add(enemy))
        {
            Debug.Log($"[DamageZone] Detect: {enemy.name}");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer != combatTargetLayer)
            return;

        EnemyHealthAndStability enemy =
            other.GetComponentInParent<EnemyHealthAndStability>();

        if (enemy != null && enemiesInside.Remove(enemy))
        {
            Debug.Log($"[DamageZone] Undetect: {enemy.name}");
        }
    }

    private bool IsValidTarget(EnemyHealthAndStability enemy)
    {
        if (enemy == null || enemy.IsDead || ownerIdentity == null)
            return false;

        CreatureIdentity targetIdentity =
            enemy.GetComponent<CreatureIdentity>();

        return targetIdentity != null &&
            CreatureCombatRules.CanTarget(
                ownerIdentity,
                targetIdentity,
                false);
    }
}