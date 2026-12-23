using UnityEngine;

/// <summary>
/// Shared movement and state-machine plumbing. Each creature still creates
/// its own State instances and owns its attack/animation-specific behavior.
/// </summary>
public abstract class CreatureMovementBase : MonoBehaviour, IEnemyDeath, IEnemyKnockdown
{
    [Header("References")]
    [SerializeField] protected StateManager stateManager;
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected GameObject enemyRoot;
    [SerializeField] protected EnemyTargeting enemyTargeting;

    [Header("Movement")]
    [SerializeField] protected float moveSpeed = 0.6f;

    [Header("Chase")]
    [SerializeField] protected float chaseSpeed = 1f;

    [Header("Pack Return")]
    [SerializeField] protected PackMember packMember;
    [SerializeField] protected float returnSpeed = 1.2f;

    [Header("Knockdown Interaction")]
    [SerializeField] protected EnemyKnockDownInteraction knockdownInteraction;

    // These slots are populated with the creature's own concrete States in Awake.
    protected IState idleState;
    protected IState walkState;
    protected IState walkRepeatState;
    protected IState deathState;
    protected IState knockdownState;
    protected IState chaseState;
    protected IState chaseAgainState;
    protected IState readyToAttackState;
    protected IState returnState;

    public bool IsIdle => IsCurrentState(idleState);
    public bool IsWalking => IsCurrentState(walkState);
    public bool IsWalkingRepeat => IsCurrentState(walkRepeatState);
    public bool IsChasing => IsCurrentState(chaseState);
    public bool IsChasingAgain => IsCurrentState(chaseAgainState);
    public bool IsReadyToAttack => IsCurrentState(readyToAttackState);
    public bool IsReturning => IsCurrentState(returnState);

    public bool IsAnimationFinished { get; private set; }
    public bool IsAnimationMovementActive { get; private set; }

    public virtual GameObject EnemyRoot => enemyRoot;
    public CreatureIdentity CurrentTarget =>
        enemyTargeting != null ? enemyTargeting.CurrentTarget : null;
    public bool NeedsToReturn => packMember != null && packMember.NeedsToReturn;

    // Slime uses the Rigidbody position; EliteSlime overrides with OwnerPosition.
    protected virtual Vector2 MovementOrigin => rb.position;

    // Some animation controllers share movement events between paired States.
    protected virtual bool CanUseWalkMovement => IsWalking;
    protected virtual bool CanUseChaseMovement => IsChasing;

    protected virtual void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (enemyTargeting == null)
            enemyTargeting = GetComponentInParent<EnemyTargeting>();

        if (packMember == null)
            packMember = GetComponentInParent<PackMember>();
    }

    protected virtual void Start()
    {
        stateManager.ChangeState(idleState);
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    protected bool IsCurrentState(IState state)
    {
        return stateManager != null && stateManager.CurrentState == state;
    }

    protected void ChangeState(IState newState)
    {
        if (stateManager == null || newState == null)
            return;

        if (stateManager.CurrentState == newState)
            return;

        IsAnimationMovementActive = false;
        stateManager.ChangeState(newState);
    }

    public void ToIdle() => ChangeState(idleState);
    public void ToWalk() => ChangeState(walkState);
    public void ToWalkRepeat() => ChangeState(walkRepeatState);
    public void ToChase() => ChangeState(chaseState);
    public void ToChaseAgain() => ChangeState(chaseAgainState);
    public void ToReadyToAttack() => ChangeState(readyToAttackState);
    public void ToReturn() => ChangeState(returnState);
    public void ToDeath() => ChangeState(deathState);
    public void ToKnockdown() => ChangeState(knockdownState);

    public void Die() => ToDeath();
    public void KnockDown() => ToKnockdown();

    // =========================
    // MOVEMENT
    // =========================

    public void Move(Vector2 direction)
    {
        if (rb == null)
            return;

        rb.linearVelocity = direction.normalized * moveSpeed;
        SetFacingDirection(direction.x);
    }

    public void StopMovement()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    public void Chase(CreatureIdentity target)
    {
        if (rb == null || target == null)
        {
            StopMovement();
            return;
        }

        Vector2 direction = target.TargetPosition - MovementOrigin;

        rb.linearVelocity = direction.normalized * chaseSpeed;
        SetFacingDirection(direction.x);
    }

    public void Chase(Vector2 direction)
    {
        MoveInDirection(direction, chaseSpeed);
    }

    // For movement that locks a direction for an animation cycle.
    protected void MoveInDirection(Vector2 direction, float speed)
    {
        if (rb == null || direction.sqrMagnitude <= 0.0001f)
        {
            StopMovement();
            return;
        }

        direction.Normalize();

        rb.linearVelocity = direction * speed;
        SetFacingDirection(direction.x);
    }

    protected void SetFacingDirection(float directionX)
    {
        if (Mathf.Approximately(directionX, 0f))
            return;

        bool faceLeft = directionX < 0;

        if (spriteRenderer != null)
            spriteRenderer.flipX = faceLeft;

        OnFacingChanged(faceLeft);
    }

    // Override for creature-specific attachments/hitboxes that need mirroring.
    protected virtual void OnFacingChanged(bool faceLeft)
    {
    }

    public void FaceTarget(CreatureIdentity target)
    {
        if (target == null)
            return;

        float directionX = target.TargetPosition.x - MovementOrigin.x;
        SetFacingDirection(directionX);
    }

    protected bool IsWithinTargetRange(CreatureIdentity target, float range)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            MovementOrigin,
            target.TargetPosition
        );

        return distance <= range;
    }

    public abstract bool IsTargetInAttackRange(CreatureIdentity target);

    // =========================
    // PACK RETURN
    // =========================

    public void MoveTowardsPackAnchor()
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

        MoveTowardsPosition(destination, returnSpeed, 0.001f);
    }

    protected void MoveTowardsPosition(Vector2 destination, float maxSpeed, float arrivalDistance)
    {
        if (rb == null)
            return;

        Vector2 direction = destination - MovementOrigin;
        float distance = direction.magnitude;

        if (distance <= arrivalDistance)
        {
            StopMovement();
            return;
        }

        float speed = Mathf.Min(
            maxSpeed,
            distance / Time.fixedDeltaTime
        );

        direction.Normalize();

        rb.linearVelocity = direction * speed;
        SetFacingDirection(direction.x);
    }

    // =========================
    // ANIMATION MOVEMENT
    // =========================

    public void SetAnimationFinished(bool finished)
    {
        IsAnimationFinished = finished;
    }

    protected void BeginAnimationMovement(bool canMove)
    {
        if (!canMove)
            return;

        IsAnimationMovementActive = true;
    }

    protected void EndAnimationMovement(bool canMove)
    {
        if (!canMove)
            return;

        IsAnimationMovementActive = false;
        StopMovement();
    }

    public void BeginWalkMovement() => BeginAnimationMovement(CanUseWalkMovement);
    public void EndWalkMovement() => EndAnimationMovement(CanUseWalkMovement);

    public void BeginChaseMovement() => BeginAnimationMovement(CanUseChaseMovement);
    public void EndChaseMovement() => EndAnimationMovement(CanUseChaseMovement);

    public void BeginReturnMovement() => BeginAnimationMovement(IsReturning);
    public void EndReturnMovement() => EndAnimationMovement(IsReturning);

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public abstract void PlayDeadAnimation();
    public abstract void PlayKnockdownAnimation();

    protected virtual string MissingKnockdownInteractionWarning =>
        "Knockdown Interaction is not assigned.";

    public void ShowKnockdownInteraction()
    {
        if (knockdownInteraction == null)
        {
            Debug.LogWarning(MissingKnockdownInteractionWarning);
            return;
        }

        knockdownInteraction.Show();
    }
}
