using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyLoseTargetRange : MonoBehaviour
{
    [Header("Owner")]
    [SerializeField] private CreatureIdentity ownerIdentity;
    [SerializeField] private EnemyTargeting ownerTargeting;

    private Collider2D rangeCollider;
    private int combatTargetLayer;

    // Xử lý trường hợp một Creature có nhiều Collider.
    private readonly Dictionary<CreatureIdentity, HashSet<Collider2D>>
        overlappingColliders = new();

    private readonly List<CreatureIdentity> destroyedTargets = new();

    private void Awake()
    {
        rangeCollider = GetComponent<Collider2D>();
        combatTargetLayer = LayerMask.NameToLayer("CombatTarget");

        if (ownerIdentity == null)
            ownerIdentity = GetComponentInParent<CreatureIdentity>();

        if (ownerTargeting == null)
            ownerTargeting = GetComponentInParent<EnemyTargeting>();

        if (!rangeCollider.isTrigger)
            Debug.LogError($"{gameObject.name}: Lose Target Range must be Is Trigger!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != combatTargetLayer)
            return;
        if (ownerIdentity == null || ownerTargeting == null)
            return;

        CreatureIdentity target =
            other.GetComponentInParent<CreatureIdentity>();

        if (target == null || target == ownerIdentity)
            return;

        if (!overlappingColliders.TryGetValue(target, out var colliders))
        {
            colliders = new HashSet<Collider2D>();
            overlappingColliders.Add(target, colliders);

            ownerTargeting.OnTargetEnteredLoseRadius(target);
        }

        colliders.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        CreatureIdentity target =
            other.GetComponentInParent<CreatureIdentity>();

        if (target == null)
            return;

        if (!overlappingColliders.TryGetValue(target, out var colliders))
            return;

        colliders.Remove(other);

        if (colliders.Count > 0)
            return;

        overlappingColliders.Remove(target);

        ownerTargeting.OnTargetExitedLoseRadius(target);
    }

    private void Update()
    {
        if (rangeCollider == null || !rangeCollider.enabled)
        {
            if (overlappingColliders.Count > 0)
            {
                overlappingColliders.Clear();
                ownerTargeting?.ClearLoseTargetRange();
            }

            return;
        }

        destroyedTargets.Clear();

        foreach (var pair in overlappingColliders)
        {
            if (pair.Key == null)
                destroyedTargets.Add(pair.Key);
        }

        foreach (CreatureIdentity target in destroyedTargets)
        {
            overlappingColliders.Remove(target);
            ownerTargeting.OnTargetDestroyed(target);
        }
    }

    private void OnDisable()
    {
        overlappingColliders.Clear();
        ownerTargeting?.ClearLoseTargetRange();
    }
}
