using System.Collections.Generic;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyPerception : MonoBehaviour
{
    [Header("Owner")]
    [SerializeField] private CreatureIdentity ownerIdentity;
    [SerializeField] private EnemyTargeting ownerTargeting;

    private Collider2D detectionCollider;

    private int combatTargetLayer;

    private readonly Dictionary<CreatureIdentity, HashSet<Collider2D>>overlappingColliders = new();

    private readonly HashSet<CreatureIdentity> detectedTargets = new();

    private readonly List<CreatureIdentity> destroyedTargets = new();

    public IReadOnlyCollection<CreatureIdentity> DetectedTargets => detectedTargets;

    private void Awake()
    {
        detectionCollider = GetComponent<Collider2D>();

        combatTargetLayer = LayerMask.NameToLayer("CombatTarget");

        if (ownerIdentity == null)
            ownerIdentity = GetComponentInParent<CreatureIdentity>();

        if (ownerTargeting == null)
            ownerTargeting = GetComponentInParent<EnemyTargeting>();

        if (ownerIdentity == null)
            Debug.LogError($"{gameObject.name}: CreatureIdentity not found in parent!");

        if (ownerTargeting == null)
            Debug.LogError($"{gameObject.name}: EnemyTargeting not found in parent!");

        if (!detectionCollider.isTrigger)
            Debug.LogError($"{gameObject.name}: Detection Collider must be Is Trigger!");
    }

    private void Update()
    {
        if (detectionCollider == null || !detectionCollider.enabled)
        {
            ClearDetection();
            return;
        }
        RefreshTargets();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ownerIdentity == null || !detectionCollider.enabled)
            return;

        // Only detect the target's body collider.
        if (other.gameObject.layer != combatTargetLayer)
            return;

        CreatureIdentity target =
            other.GetComponentInParent<CreatureIdentity>();

        if (target == null || target == ownerIdentity)
            return;

        if (!overlappingColliders.TryGetValue(target, out var colliders))
        {
            colliders = new HashSet<Collider2D>();
            overlappingColliders.Add(target, colliders);
        }

        if (!colliders.Add(other))
            return;

        UpdateTargetStatus(target);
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

        if (detectedTargets.Remove(target))
        {
            LogDetectedTargets($"Target Exited: {target.name}");
            ownerTargeting?.OnDetectedTargetsChanged();
        }
    }

    private void UpdateTargetStatus(CreatureIdentity target)
    {
        bool changed = false;

        if (IsValidTarget(target))
        {
            if (detectedTargets.Add(target))
            {
                LogDetectedTargets($"Target Detected: {target.name}");
                changed = true;
            }
        }
        else
        {
            if (detectedTargets.Remove(target))
            {
                LogDetectedTargets($"Target No Longer Valid: {target.name}");
                changed = true;
            }
        }

        if (changed)
            ownerTargeting?.OnDetectedTargetsChanged();
    }

    private bool IsValidTarget(CreatureIdentity target)
    {
        if (ownerIdentity == null || ownerTargeting == null || target == null)
            return false;

        if (!CreatureCombatRules.CanTarget(
            ownerIdentity,
            target,
            ownerTargeting.IsDeadly))
        {
            return false;
        }

        EnemyHealthAndStability health =
            target.GetComponent<EnemyHealthAndStability>();

        if (health != null && (health.IsDead || health.IsKnockedDown))
            return false;

        return true;
    }

    public void RefreshTargets()
    {
        destroyedTargets.Clear();

        foreach (var pair in overlappingColliders)
        {
            CreatureIdentity target = pair.Key;

            if (target == null)
            {
                destroyedTargets.Add(target);
                continue;
            }

            UpdateTargetStatus(target);
        }

        foreach (CreatureIdentity target in destroyedTargets)
        {
            overlappingColliders.Remove(target);
            detectedTargets.Remove(target);
        }
    }

    private void ClearDetection()
    {
        if (overlappingColliders.Count == 0 &&
            detectedTargets.Count == 0)
            return;

        overlappingColliders.Clear();
        detectedTargets.Clear();
        ownerTargeting?.OnDetectedTargetsChanged();

        Debug.Log($"[{ownerIdentity?.name}] Detection cleared.", this);
    }

    private void LogDetectedTargets(string eventMessage)
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine($"[{ownerIdentity.name}] {eventMessage}");
        builder.AppendLine(
            $"Detected Targets ({detectedTargets.Count}):"
        );

        if (detectedTargets.Count == 0)
        {
            builder.AppendLine("- Empty");
        }
        else
        {
            foreach (CreatureIdentity creature in detectedTargets)
            {
                if (creature == null)
                    continue;

                int threatScore = 0;

                if (ownerTargeting != null)
                {
                    ownerTargeting.ThreatTable.TryGetValue(
                        creature,
                        out threatScore
                    );
                }

                builder.AppendLine(
                    $"- {creature.name} ({creature.Faction} / {creature.Species}) " +
                    $"| Threat: {threatScore}"
                );
            }
        }

        Debug.Log(builder.ToString(), this);
    }

    private void OnDisable()
    {
        ClearDetection();
    }
}
