using UnityEngine;

public class EliteSlimeMovement : CreatureMovementBase
{
    [Header("References")]
    [SerializeField] private EliteSlimeAnimationManager animationManager;
    [SerializeField] private CreatureIdentity identity;
    [SerializeField] private EnemyHealthAndStability health;

    public CreatureIdentity Identity => identity;

    [Header("Attack Range")]
    [SerializeField] private float attackRange = 0.8f;

    [Header("Attack 1")]
    [SerializeField] private float attack1JumpSpeed = 1.2f;
    [SerializeField] private float attack1CooldownMin = 6f;
    [SerializeField] private float attack1CooldownMax = 10f;
    [SerializeField] private CreatureAttackHitbox attack1Hitbox;

    [Header("Attack 2")]
    [SerializeField] private float attack2Range = 0.5f;
    [SerializeField] private float attack2CooldownMin = 1f;
    [SerializeField] private float attack2CooldownMax = 2f;
    [SerializeField] private CreatureAttackHitbox attack2Hitbox;

    [Header("Attack 3")]
    [SerializeField, Range(1f, 180f)]
    private float attack3ConeAngle = 30f;
    [SerializeField] private float attack3MinRange = 3f;
    [SerializeField] private float attack3Cooldown = 5f;
    [SerializeField] private bool isTargetInAttack3Cone;

    [Header("Low Health Attack Cooldowns (<50% HP)")]
    [SerializeField] private float lowHealthAttack1CooldownMin = 1f;
    [SerializeField] private float lowHealthAttack1CooldownMax = 2f;
    [SerializeField] private float lowHealthAttack2CooldownMin = 1f;
    [SerializeField] private float lowHealthAttack2CooldownMax = 1f;
    [SerializeField] private float lowHealthAttack3Cooldown = 0f;
    [SerializeField] private bool isBelowPercentHealth;

    private float nextAttack1Time;
    private float nextAttack2Time;
    private float nextAttack3Time;

    public bool IsAttack1CooldownReady => Time.time >= nextAttack1Time;
    public bool IsAttack2CooldownReady => Time.time >= nextAttack2Time;
    public bool IsAttack3CooldownReady => Time.time >= nextAttack3Time;

    private EliteSlimeAttack1State attack1State;
    private EliteSlimeAttack2State attack2State;
    private EliteSlimeAttack3State attack3State;

    public override GameObject EnemyRoot =>
        enemyRoot != null ? enemyRoot : gameObject;

    public Vector2 OwnerPosition =>
        identity != null ? identity.OwnerPosition : (Vector2)transform.position;

    protected override Vector2 MovementOrigin => OwnerPosition;

    protected override bool CanUseWalkMovement => IsWalking || IsWalkingRepeat;
    protected override bool CanUseChaseMovement => IsChasing || IsChasingAgain;

    protected override string MissingKnockdownInteractionWarning =>
        "Elite Slime Knockdown Interaction is not assigned.";

    public bool IsAttacking1 =>
        stateManager != null && stateManager.CurrentState == attack1State;

    public bool IsAttacking2 =>
        stateManager != null && stateManager.CurrentState == attack2State;

    public bool IsAttacking3 =>
        stateManager != null && stateManager.CurrentState == attack3State;

    protected override void Awake()
    {
        base.Awake();

        if (stateManager == null)
            stateManager = GetComponent<StateManager>();

        if (animationManager == null)
            animationManager = GetComponent<EliteSlimeAnimationManager>();

        if (enemyRoot == null)
            enemyRoot = transform.root.gameObject;

        if (identity == null)
            identity = GetComponentInParent<CreatureIdentity>();

        if (health == null)
        {
            health = GetComponentInParent<EnemyHealthAndStability>();

            if (health == null && enemyRoot != null)
            {
                health = enemyRoot.GetComponentInChildren<EnemyHealthAndStability>(true);
            }
        }

        if (health == null)
        {
            Debug.LogWarning(
                $"{name}: EnemyHealthAndStability not found. " +
                "Low-health cooldown settings will not activate.",
                this
            );
        }

        if (knockdownInteraction == null)
        {
            knockdownInteraction =
                GetComponentInChildren<EnemyKnockDownInteraction>(true);
        }

        idleState = new EliteSlimeIdleState(this);
        walkState = new EliteSlimeWalkState(this);
        walkRepeatState = new EliteSlimeWalkRepeatState(this);
        deathState = new EliteSlimeDeathState(this);
        knockdownState = new EliteSlimeKnockdownState(this);
        chaseState = new EliteSlimeChaseState(this);
        chaseAgainState = new EliteSlimeChaseAgainState(this);
        readyToAttackState = new EliteSlimeReadyToAttackState(this);
        attack1State = new EliteSlimeAttack1State(this);
        attack2State = new EliteSlimeAttack2State(this);
        attack3State = new EliteSlimeAttack3State(this);
        returnState = new EliteSlimeReturnState(this);
    }

    protected override void Start()
    {
        base.Start();

        if (packMember == null)
        {
            Debug.LogWarning(
                $"{name}: PackMember not found!",
                this
            );
        }
        else if (packMember.AssignedPack == null)
        {
            Debug.LogWarning(
                $"{name}: PackAnchor is not assigned to PackMember!",
                this
            );
        }
    }

    private void Update()
    {
        bool currentlyBelowHalfHealth = IsHealthBelowPercent();

        if (currentlyBelowHalfHealth && !isBelowPercentHealth)
        {
            nextAttack3Time = Time.time;
        }

        isBelowPercentHealth = currentlyBelowHalfHealth;

        IsTargetInAttack3Cone(CurrentTarget);
    }

    private bool IsHealthBelowPercent()
    {
        if (health == null || health.MaxHp <= 0)
            return false;

        return (float)health.CurrentHp / health.MaxHp < 0.35f;
    }

    // =========================
    // TARGET CHECK
    // =========================

    public override bool IsTargetInAttackRange(CreatureIdentity target)
    {
        return IsWithinTargetRange(target, attackRange);
    }

    public bool IsTargetInAttack2Range(CreatureIdentity target)
    {
        return IsWithinTargetRange(target, attack2Range);
    }

    public bool IsTargetInAttack3Cone(CreatureIdentity target)
    {
        isTargetInAttack3Cone = false;

        if (target == null)
            return false;

        Vector2 directionToTarget =
            target.TargetPosition - OwnerPosition;

        float distance = directionToTarget.magnitude;

        // Target phải cách Elite Slime ít nhất 3 đơn vị.
        if (distance < attack3MinRange)
            return false;

        Vector2 forward = spriteRenderer != null && spriteRenderer.flipX
            ? Vector2.left
            : Vector2.right;

        // Target phải nằm phía trước.
        if (Vector2.Dot(forward, directionToTarget) <= 0f)
            return false;

        // Kiểm tra góc hình nón.
        float angle = Vector2.Angle(
            forward,
            directionToTarget
        );

        isTargetInAttack3Cone =
            angle <= attack3ConeAngle * 0.5f;

        return isTargetInAttack3Cone;
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    public void ToAttack1()
    {
        ChangeState(attack1State);
    }

    public void ToAttack2()
    {
        ChangeState(attack2State);
    }

    public void ToAttack3()
    {
        ChangeState(attack3State);
    }

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public override void PlayDeadAnimation()
    {
        animationManager.PlayDeadAnimation();
    }

    public override void PlayKnockdownAnimation()
    {
        animationManager.PlayKnockdownAnimation();
    }

    // =========================
    // ATTACK 1
    // =========================

    public void StartAttack1Cooldown()
    {
        float cooldownMin = IsHealthBelowPercent()
            ? lowHealthAttack1CooldownMin
            : attack1CooldownMin;

        float cooldownMax = IsHealthBelowPercent()
            ? lowHealthAttack1CooldownMax
            : attack1CooldownMax;

        float randomCooldown = Random.Range(
            cooldownMin,
            cooldownMax
        );

        nextAttack1Time = Time.time + randomCooldown;

        Debug.Log(
            $"[{name}] Attack 1 cooldown: {randomCooldown:F2}s",
            this
        );
    }

    public void MoveInAttackDirection(Vector2 direction)
    {
        MoveInDirection(direction, attack1JumpSpeed);
    }

    public void BeginAttack1Movement()
    {
        BeginAnimationMovement(IsAttacking1);
    }

    public void EndAttack1Movement()
    {
        EndAnimationMovement(IsAttacking1);
    }

    public void BeginAttack1Hitbox()
    {
        if (!IsAttacking1)
            return;

        attack1Hitbox?.EnableHitbox();
    }

    public void DisableAttack1Hitbox()
    {
        attack1Hitbox?.DisableHitbox();
    }

    public void EndAttack1Hitbox()
    {
        attack1Hitbox?.DisableHitbox();
    }

    // =========================
    // ATTACK 2
    // =========================

    public void StartAttack2Cooldown()
    {
        float cooldownMin = IsHealthBelowPercent()
            ? lowHealthAttack2CooldownMin
            : attack2CooldownMin;

        float cooldownMax = IsHealthBelowPercent()
            ? lowHealthAttack2CooldownMax
            : attack2CooldownMax;

        float randomCooldown = Random.Range(
            cooldownMin,
            cooldownMax
        );

        nextAttack2Time = Time.time + randomCooldown;

        Debug.Log(
            $"[{name}] Attack 2 cooldown: {randomCooldown:F2}s",
            this
        );
    }

    public void BeginAttack2Hitbox()
    {
        if (!IsAttacking2)
            return;

        attack2Hitbox?.EnableHitbox();
    }

    public void EndAttack2Hitbox()
    {
        attack2Hitbox?.DisableHitbox();
    }

    // =========================
    // ATTACK 3
    // =========================

    public void StartAttack3Cooldown()
    {
        float cooldown = IsHealthBelowPercent()
            ? lowHealthAttack3Cooldown
            : attack3Cooldown;

        nextAttack3Time = Time.time + cooldown;

        Debug.Log(
            $"[{name}] Attack 3 cooldown: {cooldown:F2}s",
            this
        );
    }

    public void ResetAttack1Cooldown()
    {
        nextAttack1Time = 0f;
    }

    public void DisableAllAttackHitboxes()
    {
        attack1Hitbox?.DisableHitbox();
        attack2Hitbox?.DisableHitbox();
    }
}
