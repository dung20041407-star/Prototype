using UnityEngine;

public class WolfMovement : CreatureMovementBase
{
    [Header("Wolf References")]
    [SerializeField] private CreatureIdentity identity;
    [SerializeField] private WolfAnimationManager animationManager;
    [SerializeField] private CreatureAttackHitbox attack1Hitbox;
    [SerializeField] private CreatureAttackHitbox attack2Hitbox;

    [Header("Attack1 Hitbox Positions (Local)")]
    [SerializeField] private Vector3 attack1HitboxRightPosition = Vector3.zero;
    [SerializeField] private Vector3 attack1HitboxLeftPosition = Vector3.zero;

    [Header("Attack2 Hitbox Positions (Local)")]
    [SerializeField]
    private Vector3 attack2HitboxRightPosition =
        new Vector3(0.203f, 0f, 0f);

    [SerializeField]
    private Vector3 attack2HitboxLeftPosition =
        new Vector3(-0.203f, 0f, 0f);

    [Header("Owner Point Positions (Local)")]
    [SerializeField] private Vector3 ownerPointRightPosition;
    [SerializeField] private Vector3 ownerPointLeftPosition;

    [Header("Target Point Positions (Local)")]
    [SerializeField] private Vector3 targetPointRightPosition;
    [SerializeField] private Vector3 targetPointLeftPosition;

    [Header("Facing")]
    [SerializeField, Min(0f)]
    private float horizontalFlipDeadZone = 0.12f;

    [Header("Wander Timing")]
    [SerializeField, Min(0f)]
    private float minIdleDuration = 0.7f;

    [SerializeField, Min(0f)]
    private float maxIdleDuration = 1.5f;

    [SerializeField, Min(0f)]
    private float minWalkDuration = 0.8f;

    [SerializeField, Min(0f)]
    private float maxWalkDuration = 1.8f;

    [Header("Attack 1 - Lunge")]
    [SerializeField, Min(0f)]
    private float attack1MinRange = 0.85f;

    [SerializeField, Min(0f)]
    private float attack1Range = 1.3f;

    [SerializeField, Min(0f)]
    private float attack1Cooldown = 4f;

    [SerializeField, Min(0f)]
    private float attack1MoveSpeed = 5.5f;

    [Header("Attack 2 - Melee")]
    [SerializeField, Min(0f)]
    private float attack2Range = 0.55f;

    [SerializeField, Min(0f)]
    private float attack2Cooldown = 1.5f;

    [Header("Attack2 Reposition")]
    [SerializeField] private Collider2D attack2AlignmentCollider;

    [SerializeField, Min(0.01f)]
    private float repositionSpeed = 2.2f;

    [SerializeField, Min(0f)]
    private float attack2MinHorizontalDistance = 0.15f;

    [SerializeField, Min(0.01f)]
    private float attack2HorizontalTolerance = 0.16f;

    [SerializeField, Min(0.01f)]
    private float attack2VerticalTolerance = 0.1f;

    [SerializeField]
    private float attack2AlignmentYOffset = 0f;

    [SerializeField, Min(0.001f)]
    private float repositionArrivalDistance = 0.01f;

    [SerializeField, Min(0.1f)]
    private float repositionAbortDistance = 2f;

    [SerializeField, Min(0f)]
    private float repositionEscapeSpeedThreshold = 0.1f;

    [Header("Reposition Timing")]
    [SerializeField, Min(0.1f)]
    private float maxRepositionDuration = 1.5f;

    [SerializeField, Min(0f)]
    private float repositionRetryDelay = 0.75f;

    private WolfRepositionState repositionState;
    private WolfAttack1State attack1State;
    private WolfAttack2State attack2State;

    private float nextAttack1Time;
    private float nextAttack2Time;
    private float nextRepositionTime;

    // Attack1 no longer has a cooldown.
    public bool IsAttack1CooldownReady =>
    Time.time >= nextAttack1Time;

    public bool IsAttack2CooldownReady =>
        Time.time >= nextAttack2Time;
    public float CurrentAttackRange =>
    IsAttack1CooldownReady || !IsAttack2CooldownReady
        ? attack1Range
        : attack2Range;
    public bool CanReposition =>
        Time.time >= nextRepositionTime;

    public float MaxRepositionDuration =>
        maxRepositionDuration;

    public bool IsRepositioning =>
        IsCurrentState(repositionState);

    public bool IsAttacking1 =>
        IsCurrentState(attack1State);

    public bool IsAttacking2 =>
        IsCurrentState(attack2State);

    public bool IsDead =>
        IsCurrentState(deathState);

    public bool IsKnockedDown =>
        IsCurrentState(knockdownState);

    public Vector2 OwnerPosition => MovementOrigin;

    public bool ShouldReturnToPack =>
        NeedsToReturn &&
        packMember != null &&
        packMember.AssignedPack != null;

    protected override Vector2 MovementOrigin =>
        identity != null
            ? identity.OwnerPosition
            : rb.position;

    // =========================
    // INITIALIZATION
    // =========================

    protected override void Awake()
    {
        ResolveWolfReferences();
        base.Awake();

        idleState = new WolfIdleState(this);
        walkState = new WolfWalkState(this);
        chaseState = new WolfChaseState(this);
        returnState = new WolfReturnState(this);

        readyToAttackState = new WolfReadyToAttackState(this);
        repositionState = new WolfRepositionState(this);

        attack1State = new WolfAttack1State(this);
        attack2State = new WolfAttack2State(this);

        knockdownState = new WolfKnockdownState(this);
        deathState = new WolfDeathState(this);
    }

    protected override void Start()
    {
        if (stateManager == null ||
            rb == null ||
            enemyRoot == null ||
            identity == null ||
            enemyTargeting == null ||
            spriteRenderer == null ||
            animationManager == null)
        {
            Debug.LogError(
                $"[{name}] Wolf is missing required references.",
                this
            );

            return;
        }

        if (attack1Hitbox == null || attack2Hitbox == null)
        {
            Debug.LogWarning(
                $"[{name}] Assign both Wolf attack hitboxes.",
                this
            );
        }

        if (attack1Range <= attack2Range)
        {
            Debug.LogWarning(
                $"[{name}] Attack1 range should exceed Attack2 range.",
                this
            );
        }

        if (attack1MinRange > attack1Range)
        {
            Debug.LogWarning(
                $"[{name}] Attack1 Min Range exceeds Attack1 Range.",
                this
            );
        }

        if (attack2AlignmentCollider == null &&
            attack2Hitbox != null)
        {
            attack2AlignmentCollider =
                attack2Hitbox.GetComponent<Collider2D>();
        }

        if (attack2AlignmentCollider == null &&
            attack2Hitbox != null)
        {
            Debug.LogWarning(
                $"[{name}] Assign the Attack2 collider for head alignment. " +
                "Using the hitbox Transform instead.",
                this
            );
        }

        if (!IsValidReferencePoint(identity.OwnerPoint) ||
            !IsValidReferencePoint(identity.TargetPoint) ||
            identity.OwnerPoint == identity.TargetPoint)
        {
            Debug.LogWarning(
                $"[{name}] Assign separate child OwnerPoint and TargetPoint.",
                this
            );
        }

        OnFacingChanged(spriteRenderer.flipX);

        DisableAllAttackHitboxes();

        base.Start();
    }

    private void ResolveWolfReferences()
    {
        if (identity == null)
            identity = GetComponentInParent<CreatureIdentity>();

        if (enemyRoot == null && identity != null)
            enemyRoot = identity.gameObject;

        if (enemyRoot == null)
            return;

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
                enemyRoot.GetComponentInChildren<WolfAnimationManager>(true);
        }

        if (spriteRenderer == null && animationManager != null)
        {
            spriteRenderer =
                animationManager.GetComponent<SpriteRenderer>();
        }

        if (knockdownInteraction == null)
        {
            knockdownInteraction =
                enemyRoot.GetComponentInChildren<EnemyKnockDownInteraction>(true);
        }

        if (attack1Hitbox == null)
        {
            Transform hitbox = enemyRoot.transform.Find(
                "Attack Hitboxes/Attack Hitbox"
            );

            if (hitbox != null)
            {
                attack1Hitbox =
                    hitbox.GetComponent<CreatureAttackHitbox>();
            }
        }

        if (attack2Hitbox == null)
        {
            Transform hitbox = enemyRoot.transform.Find(
                "Attack Hitboxes/Attack2 Hitbox"
            );

            if (hitbox != null)
            {
                attack2Hitbox =
                    hitbox.GetComponent<CreatureAttackHitbox>();
            }
        }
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
    // CHASE MOVEMENT
    // =========================

    public void Chase(CreatureIdentity target, float speedBonus)
    {
        if (rb == null || target == null)
        {
            StopMovement();
            return;
        }

        Vector2 direction;

        float maxSpeed = Mathf.Max(
            0f,
            chaseSpeed + speedBonus
        );

        if (IsTargetNearEnoughForAttack2(target))
        {
            // Approach a valid melee position instead of
            // running directly into the target.
            float side = GetAttack2Side(target);

            Vector2 destination =
                GetAttack2RepositionDestination(target, side);

            direction = destination - rb.position;

            // Maintain facing towards the target even
            // when moving backwards to adjust position.
            FaceAttack2Side(side);
        }
        else
        {
            // Normal chase movement.
            float horizontalDelta =
                target.transform.position.x - rb.position.x;

            UpdateWolfFacing(horizontalDelta);

            direction =
                target.TargetPosition - MovementOrigin;
        }

        float distance = direction.magnitude;

        if (distance <= 0.001f)
        {
            StopMovement();
            return;
        }

        // Prevent movement from overshooting the destination.
        float speed = Mathf.Min(
            maxSpeed,
            distance / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;
    }

    // =========================
    // ATTACK RANGE
    // =========================

    public override bool IsTargetInAttackRange(CreatureIdentity target)
    {
        if (IsTargetNearEnoughForAttack2(target))
            return true;

        if (!IsAttack1CooldownReady && IsAttack2CooldownReady)
            return false;

        return IsTargetInAttack1Range(target);
    }

    public bool IsTargetInAttack1Range(
        CreatureIdentity target
    )
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            MovementOrigin,
            target.TargetPosition
        );

        return distance >= attack1MinRange &&
               distance <= attack1Range;
    }

    public bool IsTargetInAttack2Range(
        CreatureIdentity target
    )
    {
        if (target == null)
            return false;

        return IsTargetInAttack2Range(
            target,
            GetAttack2Side(target)
        );
    }

    public bool IsTargetInAttack2Range(
        CreatureIdentity target,
        float side
    )
    {
        if (target == null)
            return false;

        return Vector2.Distance(
            GetAttack2OwnerPosition(side),
            target.TargetPosition
        ) <= attack2Range;
    }

    public bool IsTargetNearEnoughForAttack2(
        CreatureIdentity target
    )
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            MovementOrigin,
            target.TargetPosition
        );

        // A target that is too close for Attack1 should
        // enter melee positioning instead of normal chase.
        return distance < attack1MinRange ||

               IsTargetInAttack2Range(target) ||

               Vector2.Distance(
                   rb.position,
                   target.TargetPosition
               ) <= attack2Range;
    }

    // =========================
    // ATTACK CONDITIONS
    // =========================

    public bool CanAttack1(CreatureIdentity target)
    {
        return IsAttack1CooldownReady &&
               IsTargetInAttack1Range(target);
    }

    public bool CanAttack2(CreatureIdentity target)
    {
        if (!IsAttack2CooldownReady || target == null)
            return false;

        float side = GetAttack2Side(target);

        return IsTargetInAttack2Range(target, side) &&
               IsAttack2Aligned(target, side);
    }

    // =========================
    // ATTACK COOLDOWNS
    // =========================

    public void StartAttack1Cooldown()
    {
        nextAttack1Time = Time.time + attack1Cooldown;
    }

    public void StartAttack2Cooldown()
    {
        nextAttack2Time = Time.time + attack2Cooldown;
    }

    // =========================
    // ATTACK2 ALIGNMENT
    // =========================

    // side = -1: Wolf stands on the left of target.
    // side = +1: Wolf stands on the right of target.

    public float GetAttack2Side(CreatureIdentity target)
    {
        if (target == null)
            return spriteRenderer.flipX ? 1f : -1f;

        float deltaX =
            rb.position.x - target.transform.position.x;

        if (Mathf.Abs(deltaX) > horizontalFlipDeadZone)
        {
            return deltaX < 0f ? -1f : 1f;
        }

        // Preserve the current facing when standing
        // directly above or below the target.
        return spriteRenderer.flipX ? 1f : -1f;
    }

    private Vector2 GetAttack2AlignmentPoint(
        CreatureIdentity target
    )
    {
        return target.TargetPosition +
               new Vector2(0f, attack2AlignmentYOffset);
    }

    private Vector2 GetAttack2HeadPosition(float side)
    {
        if (attack2Hitbox == null)
            return rb.position;

        Transform hitbox = attack2Hitbox.transform;

        bool faceLeft = side > 0f;

        Vector3 localPosition = faceLeft
            ? attack2HitboxLeftPosition
            : attack2HitboxRightPosition;

        Vector3 hitboxPosition = hitbox.parent != null
            ? hitbox.parent.TransformPoint(localPosition)
            : localPosition;

        if (attack2AlignmentCollider != null)
        {
            Vector3 colliderCenter =
                attack2AlignmentCollider.transform.TransformPoint(
                    attack2AlignmentCollider.offset
                );

            hitboxPosition +=
                colliderCenter - hitbox.position;
        }

        return hitboxPosition;
    }

    private Vector2 GetAttack2OwnerPosition(float side)
    {
        if (identity == null ||
            !IsValidReferencePoint(identity.OwnerPoint) ||
            identity.OwnerPoint == identity.TargetPoint)
        {
            return OwnerPosition;
        }

        Transform point = identity.OwnerPoint;

        Vector3 localPosition = side > 0f
            ? ownerPointLeftPosition
            : ownerPointRightPosition;

        return point.parent != null
            ? (Vector2)point.parent.TransformPoint(localPosition)
            : (Vector2)localPosition;
    }

    public bool IsAttack2Aligned(
        CreatureIdentity target,
        float side
    )
    {
        if (target == null || attack2Hitbox == null)
            return false;

        Vector2 targetPosition =
            GetAttack2AlignmentPoint(target);

        float signedSideDistance =
            side * (rb.position.x - targetPosition.x);

        // Wolf must stand to either side of the target,
        // not directly above or below it.
        if (signedSideDistance < attack2MinHorizontalDistance)
            return false;

        Vector2 headDelta =
            targetPosition - GetAttack2HeadPosition(side);

        return Mathf.Abs(headDelta.x) <= attack2HorizontalTolerance &&
               Mathf.Abs(headDelta.y) <= attack2VerticalTolerance;
    }

    public bool IsAttack2Aligned(CreatureIdentity target)
    {
        return target != null &&
               IsAttack2Aligned(
                   target,
                   GetAttack2Side(target)
               );
    }

    // =========================
    // REPOSITION
    // =========================

    public Vector2 GetAttack2RepositionDestination(
        CreatureIdentity target,
        float side
    )
    {
        if (target == null)
            return rb.position;

        Vector2 targetPosition =
            GetAttack2AlignmentPoint(target);

        Vector2 headPosition =
            GetAttack2HeadPosition(side);

        Vector2 destination =
            rb.position + targetPosition - headPosition;

        float sideDistance =
            side * (destination.x - targetPosition.x);

        float minimum =
            attack2MinHorizontalDistance +
            repositionArrivalDistance;

        destination.x =
            targetPosition.x +
            side * Mathf.Max(sideDistance, minimum);

        return destination;
    }

    public bool IsWithinRepositionDistance(
        CreatureIdentity target
    )
    {
        return target != null &&
               Vector2.Distance(
                   rb.position,
                   target.TargetPosition
               ) <= repositionAbortDistance;
    }

    public bool HasReachedRepositionDestination(
        Vector2 destination
    )
    {
        return Vector2.Distance(
            rb.position,
            destination
        ) <= repositionArrivalDistance;
    }

    public void MoveTowardsAttack2Reposition(
        CreatureIdentity target,
        float side
    )
    {
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector2 destination =
            GetAttack2RepositionDestination(target, side);

        // Move horizontally first, then align vertically.
        if (side * (destination.x - rb.position.x) >
            repositionArrivalDistance)
        {
            destination.y = rb.position.y;
        }

        Vector2 delta = destination - rb.position;

        float distance = delta.magnitude;

        if (distance <= repositionArrivalDistance)
        {
            StopMovement();
            return;
        }

        float speed = Mathf.Min(
            repositionSpeed,
            distance / Time.fixedDeltaTime
        );

        rb.linearVelocity = delta.normalized * speed;

        UpdateWolfFacing(delta.x);
    }

    public void StartRepositionRetryCooldown()
    {
        nextRepositionTime =
            Time.time + repositionRetryDelay;
    }

    // =========================
    // TARGET ESCAPE DETECTION
    // =========================

    public bool IsTargetRunningAway(
        CreatureIdentity target
    )
    {
        if (target == null || rb == null)
            return false;

        Rigidbody2D targetRb =
            target.GetComponentInParent<Rigidbody2D>();

        if (targetRb == null)
            return false;

        float deltaX =
            targetRb.position.x - rb.position.x;

        float targetVelocityX =
            targetRb.linearVelocity.x;

        // Target is on the right and moving right.
        if (deltaX > 0.01f &&
            targetVelocityX > repositionEscapeSpeedThreshold)
        {
            return true;
        }

        // Target is on the left and moving left.
        if (deltaX < -0.01f &&
            targetVelocityX < -repositionEscapeSpeedThreshold)
        {
            return true;
        }

        return false;
    }

    public bool ShouldChaseInsteadOfReposition(CreatureIdentity target)
    {
        if (target == null)
            return false;

        if (!IsAttack1CooldownReady && !IsAttack2CooldownReady)
            return false;

        return IsTargetRunningAway(target) &&
               (
                   !IsAttack2Aligned(target) ||
                   !IsTargetInAttack2Range(target)
               );
    }

    public bool ShouldAbortReposition(
        CreatureIdentity target
    )
    {
        return target == null ||
               !IsWithinRepositionDistance(target) ||
               IsTargetRunningAway(target);
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    public void ToReposition()
    {
        if (!CanReposition)
            return;

        ChangeState(repositionState);
    }

    public void ToAttack1()
    {
        ChangeState(attack1State);
    }

    public void ToAttack2()
    {
        ChangeState(attack2State);
    }

    // =========================
    // ATTACK1 MOVEMENT
    // =========================

    public void BeginAttack1Movement()
    {
        BeginAnimationMovement(
            IsAttacking1 && !IsAnimationFinished
        );
    }

    public void EndAttack1Movement()
    {
        EndAnimationMovement(IsAttacking1);
    }

    public void MoveInAttackDirection(Vector2 direction)
    {
        MoveInDirection(
            direction,
            attack1MoveSpeed
        );
    }

    // =========================
    // ATTACK HITBOXES
    // =========================

    public void BeginAttack1Hitbox()
    {
        if (IsAttacking1 && !IsAnimationFinished)
        {
            attack1Hitbox?.EnableHitbox();
        }
    }

    public void EndAttack1Hitbox()
    {
        attack1Hitbox?.DisableHitbox();
    }

    public void BeginAttack2Hitbox()
    {
        if (IsAttacking2 && !IsAnimationFinished)
        {
            attack2Hitbox?.EnableHitbox();
        }
    }

    public void EndAttack2Hitbox()
    {
        attack2Hitbox?.DisableHitbox();
    }

    public void DisableAllAttackHitboxes()
    {
        EndAttack1Hitbox();
        EndAttack2Hitbox();
    }

    // =========================
    // FACING
    // =========================

    private void UpdateWolfFacing(float horizontalDelta)
    {
        if (Mathf.Abs(horizontalDelta) <= horizontalFlipDeadZone)
            return;

        SetFacingDirection(horizontalDelta);
    }

    public void FaceTargetForAttack2(
        CreatureIdentity target
    )
    {
        if (target != null)
        {
            FaceAttack2Side(
                GetAttack2Side(target)
            );
        }
    }

    public void FaceAttack2Side(float side)
    {
        SetFacingDirection(-side);
    }

    // =========================
    // FLIP POSITIONS
    // =========================

    protected override void OnFacingChanged(bool faceLeft)
    {
        if (attack1Hitbox != null)
        {
            attack1Hitbox.transform.localPosition = faceLeft
                ? attack1HitboxLeftPosition
                : attack1HitboxRightPosition;
        }

        if (attack2Hitbox != null)
        {
            attack2Hitbox.transform.localPosition = faceLeft
                ? attack2HitboxLeftPosition
                : attack2HitboxRightPosition;
        }

        if (identity == null)
            return;

        Transform ownerPoint = identity.OwnerPoint;
        Transform targetPoint = identity.TargetPoint;

        if (ownerPoint == targetPoint)
            return;

        if (IsValidReferencePoint(ownerPoint))
        {
            ownerPoint.localPosition = faceLeft
                ? ownerPointLeftPosition
                : ownerPointRightPosition;
        }

        if (IsValidReferencePoint(targetPoint))
        {
            targetPoint.localPosition = faceLeft
                ? targetPointLeftPosition
                : targetPointRightPosition;
        }
    }

    private bool IsValidReferencePoint(Transform point)
    {
        return identity != null &&
               point != null &&
               point != identity.transform &&
               point.IsChildOf(identity.transform);
    }

    // =========================
    // PACK RETURN
    // =========================

    public void MoveTowardsWolfPackAnchor()
    {
        if (rb == null ||
            packMember == null ||
            packMember.AssignedPack == null)
        {
            StopMovement();
            return;
        }

        Vector2 destination =
            packMember.AssignedPack.transform.position;

        Vector2 direction =
            destination - MovementOrigin;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
        {
            StopMovement();
            return;
        }

        float speed = Mathf.Min(
            returnSpeed,
            distance / Time.fixedDeltaTime
        );

        rb.linearVelocity = direction.normalized * speed;

        float horizontalDelta =
            destination.x - rb.position.x;

        UpdateWolfFacing(horizontalDelta);
    }

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public override void PlayDeadAnimation()
    {
        animationManager?.TriggerDeath();
    }

    public override void PlayKnockdownAnimation()
    {
        animationManager?.TriggerKnockdown();
    }
}