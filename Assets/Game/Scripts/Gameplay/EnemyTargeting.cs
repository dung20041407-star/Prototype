using System.Collections.Generic;
using UnityEngine;

public enum AggressionType
{
    Neutral,
    Aggressive,
    Deadly
}

public class EnemyTargeting : MonoBehaviour
{
    [Header("Aggression")]
    [SerializeField] private AggressionType aggressionType;
    [SerializeField] private bool isAggressive;

    [Header("References")]
    [SerializeField] private CreatureIdentity ownerIdentity;
    [SerializeField] private EnemyPerception perception;

    [Header("Threat")]
    [SerializeField] private float threatResetInterval = 5f;

    private float nextThreatResetTime;

    private readonly Dictionary<CreatureIdentity, int> threatTable = new();

    private readonly HashSet<CreatureIdentity> targetsWithinLoseRadius = new();

    public AggressionType Type => aggressionType;
    public bool IsAggressive => isAggressive;
    public bool IsDeadly => aggressionType == AggressionType.Deadly;

    public CreatureIdentity CurrentTarget { get; private set; }

    public IReadOnlyDictionary<CreatureIdentity, int> ThreatTable => threatTable;

    private void Awake()
    {
        if (ownerIdentity == null)
            ownerIdentity = GetComponent<CreatureIdentity>();

        if (perception == null)
            perception = GetComponentInChildren<EnemyPerception>(true);

        isAggressive = aggressionType != AggressionType.Neutral;

        nextThreatResetTime = Time.time + threatResetInterval;
    }

    private void Update()
    {
        if (threatResetInterval <= 0f)
            return;

        if (Time.time < nextThreatResetTime)
            return;

        nextThreatResetTime = Time.time + threatResetInterval;

        ResetThreatScores();
    }

    private void ResetThreatScores()
    {
        List<CreatureIdentity> targets = new List<CreatureIdentity>(threatTable.Keys);

        foreach (CreatureIdentity target in targets)
        {
            if (target == null)
            {
                threatTable.Remove(target);
                continue;
            }

            threatTable[target] = 0;
        }

        SelectTarget(false);
    }

    public void BecomeAggressive()
    {
        if (isAggressive)
            return;

        isAggressive = true;

        Debug.Log($"[{gameObject.name}] Became Aggressive!");

        SelectTarget();
    }

    public void RegisterThreat(
        CreatureIdentity attacker,
        int actualHpDamage)
    {
        if (attacker == null || attacker == ownerIdentity)
            return;

        actualHpDamage = Mathf.Max(0, actualHpDamage);

        threatTable.TryGetValue(attacker, out int currentThreat);

        threatTable[attacker] = currentThreat + actualHpDamage;

        Debug.Log(
            $"[{gameObject.name}] Threat Updated: {attacker.name} | " +
            $"+{actualHpDamage} | Total: {threatTable[attacker]}"
        );

        SelectTarget();
    }

    public void OnDetectedTargetsChanged()
    {
        SelectTarget();
    }

    public void OnTargetEnteredLoseRadius(CreatureIdentity target)
    {
        if (target == null)
            return;

        targetsWithinLoseRadius.Add(target);
    }

    public void OnTargetExitedLoseRadius(CreatureIdentity target)
    {
        if (target == null)
            return;

        targetsWithinLoseRadius.Remove(target);
        threatTable.Remove(target);

        if (CurrentTarget == target)
            CurrentTarget = null;

        Debug.Log($"[{gameObject.name}] Forgot Target: {target.name}");

        SelectTarget();
    }

    public void ClearLoseTargetRange()
    {
        targetsWithinLoseRadius.Clear();
        threatTable.Clear();

        SetCurrentTarget(null);
    }

    public void SelectTarget(bool keepCurrentTarget = true)
    {
        if (!isAggressive || ownerIdentity == null || perception == null)
        {
            SetCurrentTarget(null);
            return;
        }

        HashSet<CreatureIdentity> candidates = new();

        foreach (CreatureIdentity target in perception.DetectedTargets)
        {
            if (target == null || !IsAlive(target))
                continue;

            if (!CreatureCombatRules.CanTarget(
                ownerIdentity,
                target,
                IsDeadly))
                continue;

            candidates.Add(target);
        }

        foreach (var pair in threatTable)
        {
            CreatureIdentity attacker = pair.Key;

            if (attacker == null ||
                !targetsWithinLoseRadius.Contains(attacker))
                continue;

            if (!IsAlive(attacker))
                continue;

            if (!CanStillDamageOwner(attacker))
                continue;

            candidates.Add(attacker);
        }

        if (CurrentTarget != null &&
            targetsWithinLoseRadius.Contains(CurrentTarget) &&
            IsAlive(CurrentTarget))
        {
            bool normallyValid = CreatureCombatRules.CanTarget(
                ownerIdentity,
                CurrentTarget,
                IsDeadly
            );

            if (normallyValid || CanStillDamageOwner(CurrentTarget))
                candidates.Add(CurrentTarget);
        }

        if (candidates.Count == 0)
        {
            SetCurrentTarget(null);
            return;
        }

        int highestThreat = -1;

        HashSet<CreatureIdentity> highestThreatTargets = new();

        foreach (CreatureIdentity candidate in candidates)
        {
            threatTable.TryGetValue(candidate, out int score);

            if (score > highestThreat)
            {
                highestThreat = score;
                highestThreatTargets.Clear();
                highestThreatTargets.Add(candidate);
            }
            else if (score == highestThreat)
            {
                highestThreatTargets.Add(candidate);
            }
        }

        if (keepCurrentTarget &&
            CurrentTarget != null &&
            highestThreatTargets.Contains(CurrentTarget))
        {
            return;
        }

        CreatureIdentity bestTarget = null;

        float shortestDistance = float.MaxValue;

        foreach (CreatureIdentity candidate in highestThreatTargets)
        {
            float distance = (
                candidate.transform.position - transform.position
            ).sqrMagnitude;

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                bestTarget = candidate;
            }
        }

        SetCurrentTarget(bestTarget);
    }

    private bool IsAlive(CreatureIdentity target)
    {
        if (target == null)
            return false;

        EnemyHealthAndStability health =
            target.GetComponent<EnemyHealthAndStability>();

        return health == null ||
               (!health.IsDead && !health.IsKnockedDown);
    }

    private bool CanStillDamageOwner(CreatureIdentity attacker)
    {
        EnemyTargeting attackerTargeting =
            attacker.GetComponent<EnemyTargeting>();

        bool attackerIsDeadly =
            attackerTargeting != null &&
            attackerTargeting.IsDeadly;

        return CreatureCombatRules.CanDamage(
            attacker,
            ownerIdentity,
            attackerIsDeadly
        );
    }

    private void SetCurrentTarget(CreatureIdentity target)
    {
        if (CurrentTarget == target)
            return;

        string previousTarget =
            CurrentTarget != null ? CurrentTarget.name : "None";

        string newTarget =
            target != null ? target.name : "None";

        CurrentTarget = target;

        Debug.Log(
            $"[{gameObject.name}] CurrentTarget: " +
            $"{previousTarget} -> {newTarget}"
        );
    }

    public void OnTargetDestroyed(CreatureIdentity target)
    {
        if (ReferenceEquals(target, null))
            return;

        targetsWithinLoseRadius.Remove(target);
        threatTable.Remove(target);

        if (ReferenceEquals(CurrentTarget, target))
            CurrentTarget = null;

        SelectTarget();
    }
}
