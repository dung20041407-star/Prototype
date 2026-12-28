using UnityEngine;

public class CrystalBoarMovement : CreatureMovementBase
{
    [Header("Crystal Boar References")]
    [SerializeField] private CreatureIdentity identity;
    [SerializeField] private CrystalBoarAnimationManager animationManager;
    [SerializeField] private CreatureAttackHitbox attackHitbox;
    [SerializeField] private CreatureAttackHitbox rollHitbox;

    [Header("Wander Timing")]
    [SerializeField, Min(0f)] private float minIdleDuration = 0.7f;
    [SerializeField, Min(0f)] private float maxIdleDuration = 1.5f;
    [SerializeField, Min(0f)] private float minWalkDuration = 0.8f;
    [SerializeField, Min(0f)] private float maxWalkDuration = 1.8f;

    [Header("Attack")]
    [SerializeField, Min(0f)] private float attackRange = 0.6f;
    [SerializeField, Min(0f)] private float attackCooldown = 1f;

    [Header("Attack Hitbox Positions")]
    [SerializeField] private Vector3 attackHitboxRightPosition;
    [SerializeField] private Vector3 attackHitboxLeftPosition;

    [Header("Roll Conditions")]
    [SerializeField, Min(0f)] private float rollMinDistance = 1.5f;
    [SerializeField, Min(0f)] private float rollChaseDelay = 1.5f;
    [SerializeField, Min(0f)] private float rollCooldown = 7f;

    [Header("Roll Movement")]
    [SerializeField, Min(0.1f)] private float rollDuration = 3f;
    [SerializeField, Min(0.1f)] private float rollMaxSpeed = 6f;
    [SerializeField, Min(0f)] private float rollAcceleration = 2.5f;
    [SerializeField, Min(0f)] private float rollTurnSpeed = 120f;

    [Header("Roll Stop")]
    [SerializeField, Min(0f)] private float rollBounceSpeed = 3f;

    [Header("Facing")]
    [SerializeField, Min(0f)]
    private float horizontalFlipDeadZone = 0.1f;

    [Header("Attack Reposition")]
    [SerializeField, Min(0.01f)]
    private float repositionSpeed = 1.5f;

    [SerializeField, Min(0f)]
    private float attackMinHorizontalDistance = 0.25f;

    [SerializeField, Min(0f)]
    private float attackPreferredHorizontalDistance = 0.4f;

    [SerializeField, Min(0.01f)]
    private float attackVerticalTolerance = 0.08f;

    [SerializeField]
    private float attackAlignmentYOffset = 0f;

    [SerializeField, Min(0.1f)]
    private float maxRepositionDuration = 1.5f;

    private CrystalBoarRepositionState repositionState;

    public bool IsRepositioning =>
        IsCurrentState(repositionState);

    public float MaxRepositionDuration =>
        maxRepositionDuration;

    private CrystalBoarAttackState attackState;
    private CrystalBoarRollStartState rollStartState;
    private CrystalBoarRollState rollState;
    private CrystalBoarRollStopState rollStopState;

    private float nextAttackTime;
    private float nextRollTime;

    public bool IsAttacking => IsCurrentState(attackState);
    public bool IsRollStarting => IsCurrentState(rollStartState);
    public bool IsRolling => IsCurrentState(rollState);
    public bool IsRollStopping => IsCurrentState(rollStopState);

    public bool IsDead => IsCurrentState(deathState);
    public bool IsKnockedDown => IsCurrentState(knockdownState);

    public bool IsAttackCooldownReady =>
        Time.time >= nextAttackTime;

    public bool IsRollCooldownReady =>
        Time.time >= nextRollTime;

    public bool ShouldReturnToPack =>
        NeedsToReturn &&
        packMember != null &&
        packMember.AssignedPack != null;

    public float RollChaseDelay => rollChaseDelay;
    public float RollDuration => rollDuration;
    public float RollMaxSpeed => rollMaxSpeed;
    public float RollAcceleration => rollAcceleration;
    public float RollTurnSpeed => rollTurnSpeed;
    public float RollBounceSpeed => rollBounceSpeed;
    public float ChaseSpeed => chaseSpeed;

    public Vector2 RollDirection { get; private set; }
    public float CurrentRollSpeed { get; private set; }
    public bool HasHitTarget { get; private set; }

    public bool IsWaitingForAttack =>
        IsChasing &&
        CurrentTarget != null &&
        IsTargetInAttackRange(CurrentTarget) &&
        !IsAttackCooldownReady;

    public float RollStopProgress =>
        animationManager.RollStopProgress;

    protected override Vector2 MovementOrigin =>
        identity != null
            ? identity.OwnerPosition
            : rb.position;

    // =========================
    // INITIALIZATION
    // =========================

    protected override void Awake()
    {
        if (identity == null)
            identity = GetComponentInParent<CreatureIdentity>();

        if (enemyRoot == null && identity != null)
            enemyRoot = identity.gameObject;

        if (enemyRoot != null)
        {
            if (rb == null)
                rb = enemyRoot.GetComponent<Rigidbody2D>();

            if (stateManager == null)
            {
                stateManager =
                    enemyRoot.GetComponentInChildren<StateManager>(true);
            }

            if (animationManager == null)
            {
                animationManager =
                    enemyRoot.GetComponentInChildren
                        <CrystalBoarAnimationManager>(true);
            }

            if (spriteRenderer == null && animationManager != null)
            {
                spriteRenderer =
                    animationManager.GetComponent<SpriteRenderer>();
            }

            if (knockdownInteraction == null)
            {
                knockdownInteraction =
                    enemyRoot.GetComponentInChildren
                        <EnemyKnockDownInteraction>(true);
            }
        }

        base.Awake();

        idleState = new CrystalBoarIdleState(this);
        walkState = new CrystalBoarWalkState(this);
        chaseState = new CrystalBoarChaseState(this);
        returnState = new CrystalBoarReturnState(this);

        attackState = new CrystalBoarAttackState(this);

        rollStartState = new CrystalBoarRollStartState(this);
        rollState = new CrystalBoarRollState(this);
        rollStopState = new CrystalBoarRollStopState(this);

        knockdownState = new CrystalBoarKnockdownState(this);
        deathState = new CrystalBoarDeathState(this);

        repositionState = new CrystalBoarRepositionState(this);
    }

    protected override void Start()
    {
        if (stateManager == null ||
            rb == null ||
            identity == null ||
            enemyRoot == null ||
            enemyTargeting == null ||
            spriteRenderer == null ||
            animationManager == null ||
            attackHitbox == null ||
            rollHitbox == null ||
            attackHitbox == rollHitbox)
        {
            Debug.LogError(
                "[CrystalBoar] Missing or invalid references.",
                this
            );

            return;
        }

        DisableAllAttackHitboxes();

        OnFacingChanged(spriteRenderer.flipX);

        base.Start();
    }

    private void OnEnable()
    {
        if (rollHitbox != null)
            rollHitbox.OnTargetHit += HandleRollHit;
    }

    private void OnDisable()
    {
        if (rollHitbox != null)
            rollHitbox.OnTargetHit -= HandleRollHit;

        DisableAllAttackHitboxes();
    }

    // =========================
    // WANDER TIMING
    // =========================

    public float GetIdleDuration()
    {
        return Random.Range(
            Mathf.Min(minIdleDuration, maxIdleDuration),
            Mathf.Max(minIdleDuration, maxIdleDuration)
        );
    }

    public float GetWalkDuration()
    {
        return Random.Range(
            Mathf.Min(minWalkDuration, maxWalkDuration),
            Mathf.Max(minWalkDuration, maxWalkDuration)
        );
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    public void ToAttack()
    {
        ChangeState(attackState);
    }

    public void ToRollStart()
    {
        if (!IsChasing)
            return;

        ChangeState(rollStartState);
    }

    public void ToRoll()
    {
        if (!IsRollStarting)
            return;

        ChangeState(rollState);
    }

    public void ToRollStop(bool hitTarget)
    {
        if (!IsRolling)
            return;

        HasHitTarget = hitTarget;

        ChangeState(rollStopState);
    }

    public void ResolveNextState()
    {
        if (CurrentTarget != null)
        {
            ToChase();
            return;
        }

        if (ShouldReturnToPack)
            ToReturn();
        else
            ToIdle();
    }

    // =========================
    // ATTACK CONDITIONS
    // =========================

    public override bool IsTargetInAttackRange(
        CreatureIdentity target
    )
    {
        return IsWithinTargetRange(target, attackRange);
    }

    public bool CanAttack(CreatureIdentity target)
    {
        return IsAttackCooldownReady &&
               IsTargetInAttackRange(target) &&
               IsAttackAligned(target);
    }

    public bool CanRoll(CreatureIdentity target)
    {
        if (target == null || !IsRollCooldownReady)
            return false;

        if (IsTargetInAttackRange(target))
            return false;

        float distance = Vector2.Distance(
            MovementOrigin,
            target.TargetPosition
        );

        return distance >= rollMinDistance;
    }

    public void StartAttackCooldown()
    {
        nextAttackTime = Time.time + attackCooldown;
    }

    public void StartRollCooldown()
    {
        nextRollTime = Time.time + rollCooldown;
    }

    // =========================
    // CHASE MOVEMENT
    // =========================

    public void ChaseTarget(CreatureIdentity target)
    {
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector2 direction =
            target.TargetPosition - MovementOrigin;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            StopMovement();
            return;
        }

        rb.linearVelocity =
            direction.normalized * chaseSpeed;

        UpdateFacing(
            target.transform.position.x - rb.position.x
        );
    }

    public Vector2 GetTargetDirection(
        CreatureIdentity target
    )
    {
        if (target == null)
            return Vector2.zero;

        return (
            target.TargetPosition - MovementOrigin
        ).normalized;
    }

    // =========================
    // ROLL MOVEMENT
    // =========================

    public void InitializeRoll()
    {
        HasHitTarget = false;

        RollDirection = GetTargetDirection(CurrentTarget);

        if (RollDirection.sqrMagnitude <= 0.0001f)
        {
            RollDirection = spriteRenderer.flipX
                ? Vector2.left
                : Vector2.right;
        }

        CurrentRollSpeed = Mathf.Min(
            chaseSpeed,
            rollMaxSpeed
        );
    }

    public void UpdateRollMovement(
        CreatureIdentity target
    )
    {
        if (target == null)
            return;

        Vector2 desiredDirection =
            GetTargetDirection(target);

        if (desiredDirection.sqrMagnitude > 0.0001f)
        {
            float currentAngle = Mathf.Atan2(
                RollDirection.y,
                RollDirection.x
            ) * Mathf.Rad2Deg;

            float targetAngle = Mathf.Atan2(
                desiredDirection.y,
                desiredDirection.x
            ) * Mathf.Rad2Deg;

            float newAngle = Mathf.MoveTowardsAngle(
                currentAngle,
                targetAngle,
                rollTurnSpeed * Time.fixedDeltaTime
            );

            float radians = newAngle * Mathf.Deg2Rad;

            RollDirection = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            );
        }

        CurrentRollSpeed = Mathf.MoveTowards(
            CurrentRollSpeed,
            rollMaxSpeed,
            rollAcceleration * Time.fixedDeltaTime
        );

        rb.linearVelocity =
            RollDirection * CurrentRollSpeed;

        UpdateFacing(RollDirection.x);
    }

    public void MoveDuringRollStop(
        Vector2 direction,
        float speed
    )
    {
        rb.linearVelocity = direction * speed;
    }

    // =========================
    // HITBOXES
    // =========================

    public void BeginAttackHitbox()
    {
        if (IsAttacking && !IsAnimationFinished)
            attackHitbox?.EnableHitbox();
    }

    public void EndAttackHitbox()
    {
        attackHitbox?.DisableHitbox();
    }

    public void BeginRollHitbox()
    {
        if (IsRolling)
            rollHitbox?.EnableHitbox();
    }

    public void EndRollHitbox()
    {
        rollHitbox?.DisableHitbox();
    }

    public void DisableAllAttackHitboxes()
    {
        EndAttackHitbox();
        EndRollHitbox();
    }

    private void HandleRollHit(CreatureIdentity target)
    {
        if (!IsRolling || HasHitTarget)
            return;

        EndRollHitbox();

        ToRollStop(true);
    }

    // =========================
    // FACING
    // =========================

    private void UpdateFacing(float horizontalDelta)
    {
        if (Mathf.Abs(horizontalDelta) <=
            horizontalFlipDeadZone)
        {
            return;
        }

        SetFacingDirection(horizontalDelta);
    }

    public void FaceAttackTarget(CreatureIdentity target)
    {
        if (target == null)
            return;

        UpdateFacing(
            target.transform.position.x - rb.position.x
        );
    }

    protected override void OnFacingChanged(bool faceLeft)
    {
        if (attackHitbox != null)
        {
            attackHitbox.transform.localPosition = faceLeft
                ? attackHitboxLeftPosition
                : attackHitboxRightPosition;
        }
    }

    // =========================
    // DEATH AND KNOCKDOWN
    // =========================

    public override void PlayDeadAnimation()
    {
        animationManager?.TriggerDeath();
    }

    public override void PlayKnockdownAnimation()
    {
        animationManager?.TriggerKnockdown();
    }
    // =========================
    // ATTACK REPOSITION
    // =========================

    public void ToReposition()
    {
        ChangeState(repositionState);
    }

    public float GetRepositionSide(CreatureIdentity target)
    {
        float deltaX =
            rb.position.x - target.TargetPosition.x;

        if (Mathf.Abs(deltaX) > horizontalFlipDeadZone)
            return deltaX < 0f ? -1f : 1f;

        // Preserve facing when vertically aligned.
        return spriteRenderer.flipX ? 1f : -1f;
    }

    public Vector2 GetAttackAlignmentPoint(
        CreatureIdentity target
    )
    {
        return target.TargetPosition +
               new Vector2(0f, attackAlignmentYOffset);
    }

    public bool IsAttackAligned(CreatureIdentity target)
    {
        if (target == null)
            return false;

        Vector2 targetPosition =
            GetAttackAlignmentPoint(target);

        float horizontalDistance = Mathf.Abs(
            targetPosition.x - rb.position.x
        );

        float verticalDistance = Mathf.Abs(
            targetPosition.y - rb.position.y
        );

        return horizontalDistance >= attackMinHorizontalDistance &&
               verticalDistance <= attackVerticalTolerance;
    }

    public void MoveTowardsReposition(
        CreatureIdentity target,
        float side
    )
    {
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector2 targetPosition =
            GetAttackAlignmentPoint(target);

        float preferredDistance = Mathf.Max(
            attackMinHorizontalDistance,
            attackPreferredHorizontalDistance
        );

        float signedDistance =
            side * (rb.position.x - targetPosition.x);

        Vector2 destination = targetPosition;

        // Keep existing horizontal distance when sufficient.
        destination.x = signedDistance >= attackMinHorizontalDistance
            ? rb.position.x
            : targetPosition.x + side * preferredDistance;

        Vector2 direction = destination - rb.position;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
        {
            StopMovement();
            return;
        }

        float speed = Mathf.Min(
            repositionSpeed,
            distance / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;

        // Always face the target while repositioning.
        SetFacingDirection(-side);
    }

    public void FaceRepositionSide(float side)
    {
        SetFacingDirection(-side);
    }
}
