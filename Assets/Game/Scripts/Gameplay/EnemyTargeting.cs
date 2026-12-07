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

    // Lưu điểm đe dọa của từng cá thể.
    private readonly Dictionary<CreatureIdentity, int> threatTable = new();

    // Các cá thể còn nằm trong Lose Target Radius.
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

        // Neutral bắt đầu false.
        // Aggressive và Deadly bắt đầu true.
        isAggressive = aggressionType != AggressionType.Neutral;
    }

    // Neutral chuyển sang trạng thái sẵn sàng chiến đấu.
    public void BecomeAggressive()
    {
        if (isAggressive)
            return;

        isAggressive = true;

        Debug.Log($"[{gameObject.name}] Became Aggressive!");

        SelectTarget();
    }

    // Cộng HP Damage thực tế vào Threat của Attacker.
    public void RegisterThreat(CreatureIdentity attacker, int actualHpDamage)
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

    // Được EnemyPerception gọi khi danh sách Detection thay đổi.
    public void OnDetectedTargetsChanged()
    {
        SelectTarget();
    }

    // Được EnemyLoseTargetRange gọi khi mục tiêu đi vào vòng ngoài.
    public void OnTargetEnteredLoseRadius(CreatureIdentity target)
    {
        if (target == null)
            return;

        targetsWithinLoseRadius.Add(target);
    }

    // Được EnemyLoseTargetRange gọi khi mục tiêu rời vòng ngoài.
    public void OnTargetExitedLoseRadius(CreatureIdentity target)
    {
        if (target == null)
            return;

        targetsWithinLoseRadius.Remove(target);
        threatTable.Remove(target);

        if (CurrentTarget == target)
            CurrentTarget = null;

        Debug.Log(
            $"[{gameObject.name}] Forgot Target: {target.name}"
        );

        SelectTarget();
    }

    // Xóa dữ liệu khi Lose Target Collider bị tắt.
    public void ClearLoseTargetRange()
    {
        targetsWithinLoseRadius.Clear();
        threatTable.Clear();

        SetCurrentTarget(null);
    }

    public void SelectTarget()
    {
        if (!isAggressive || ownerIdentity == null || perception == null)
        {
            SetCurrentTarget(null);
            return;
        }

        HashSet<CreatureIdentity> candidates = new();

        // 1. Các mục tiêu hiện đang nằm trong Detection Radius.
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

        // 2. Các mục tiêu đã từng gây sát thương,
        // nhưng vẫn còn nằm trong Lose Target Radius.
        foreach (var pair in threatTable)
        {
            CreatureIdentity attacker = pair.Key;

            if (attacker == null || !targetsWithinLoseRadius.Contains(attacker))
                continue;

            if (!IsAlive(attacker))
                continue;

            // Cho phép phản công cả Deadly cùng loài,
            // nếu đối tượng đó thực sự có thể gây sát thương cho mình.
            if (!CanStillDamageOwner(attacker))
                continue;

            candidates.Add(attacker);
        }

        // 3. Giữ CurrentTarget nếu nó đã rời Detection Radius
        // nhưng vẫn nằm trong Lose Target Radius.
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

        // 4. Tìm Threat Score cao nhất.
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

        // Nếu CurrentTarget vẫn đồng điểm cao nhất,
        // giữ nguyên để tránh đổi mục tiêu liên tục.
        if (CurrentTarget != null &&
            highestThreatTargets.Contains(CurrentTarget))
        {
            return;
        }

        // Nếu bằng điểm, chọn mục tiêu gần nhất.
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

        return health == null || (!health.IsDead && !health.IsKnockedDown);
    }

    // Kiểm tra Attacker còn có quyền gây sát thương lên Owner không.
    private bool CanStillDamageOwner(CreatureIdentity attacker)
    {
        EnemyTargeting attackerTargeting =
            attacker.GetComponent<EnemyTargeting>();

        bool attackerIsDeadly =
            attackerTargeting != null && attackerTargeting.IsDeadly;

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

        string previousTarget = CurrentTarget != null ? CurrentTarget.name : "None";

        string newTarget = target != null ? target.name : "None";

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
