using UnityEngine;

public class SlimeMovement : CreatureMovementBase
{
    [Header("References")]
    [SerializeField] private SlimeAnimationManager slimeAnimationManager;

    [Header("Attack Range")]
    [SerializeField] private float attackRange = 0.8f;
    [Header("Attack 1")]
    [SerializeField] private float attack1JumpSpeed = 1.2f;
    [SerializeField] private float minAttack1Cooldown = 3f;
    [SerializeField] private float maxAttack1Cooldown = 5f;

    [Header("Attack 2")]
    [SerializeField] private float attack2Range = 0.5f;
    public float CurrentAttackRange => IsAttack1CooldownReady ? attackRange : attack2Range;
    [Header("Reposition")]
    [SerializeField] private float repositionSpeed = 1f;
    [SerializeField] private float repositionHorizontalOffset = 0.35f;
    [SerializeField] private float repositionYThreshold = 0.2f;
    [SerializeField] private float repositionArrivalDistance = 0.05f;
    [SerializeField] private CreatureAttackHitbox slimeAttackHitbox;
    [SerializeField] private CreatureAttackHitbox slimeAttack2Hitbox;

    private SlimeReturnAgainState returnAgainState;

    public bool IsReturningAgain => stateManager.CurrentState == returnAgainState;

    private Vector3 attack2HitboxRootLocalPosition;
    private float nextAttack1Time;
    public bool IsAttack1CooldownReady => Time.time >= nextAttack1Time;

    private SlimeAttackState attackState;
    private SlimeAttack2State attack2State;
    private SlimeRepositionState repositionState;

    public bool IsAttacking => stateManager.CurrentState == attackState;
    public bool IsAttacking1 => stateManager.CurrentState == attackState;
    public bool IsAttacking2 => stateManager.CurrentState == attack2State;
    public bool IsRepositioning => stateManager.CurrentState == repositionState;

    protected override void Awake()
    {
        base.Awake();

        if (slimeAttackHitbox == null && enemyRoot != null)
        {
            slimeAttackHitbox = enemyRoot.GetComponentInChildren<CreatureAttackHitbox>(true);
        }
        Transform rootTransform = enemyRoot != null
            ? enemyRoot.transform
            : transform;

        if (slimeAttack2Hitbox != null)
        {
            attack2HitboxRootLocalPosition =
                rootTransform.InverseTransformPoint(
                    slimeAttack2Hitbox.transform.position
                );
        }
        idleState = new SlimeIdleState(this);
        walkState = new SlimeWalkState(this);
        walkRepeatState = new SlimeWalkRepeatState(this);
        deathState = new SlimeDeathState(this);
        knockdownState = new SlimeKnockdownState(this);
        chaseState = new SlimeChaseState(this);
        chaseAgainState = new SlimeChaseAgainState(this);
        attackState = new SlimeAttackState(this);
        attack2State = new SlimeAttack2State(this);
        readyToAttackState = new SlimeReadyToAttackState(this);
        repositionState = new SlimeRepositionState(this);
        returnState = new SlimeReturnState(this);
        returnAgainState = new SlimeReturnAgainState(this);
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    public void ToAttack()
    {
        ChangeState(attackState);
    }

    public void ToAttack2()
    {
        ChangeState(attack2State);
    }

    public void ToReposition()
    {
        ChangeState(repositionState);
    }

    public void ToReturnAgain()
    {
        ChangeState(returnAgainState);
    }

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public override void PlayDeadAnimation()
    {
        slimeAnimationManager.PlayDeadAnimation();
    }

    public override void PlayKnockdownAnimation()
    {
        slimeAnimationManager.PlayKnockdownAnimation();
    }

    // =========================
    // TARGET CHECK
    // =========================

    public override bool IsTargetInAttackRange(CreatureIdentity target)
    {
        return IsWithinTargetRange(target, CurrentAttackRange);
    }

    public bool IsTargetInAttack1Range(CreatureIdentity target)
    {
        return IsWithinTargetRange(target, attackRange);
    }

    public bool IsTargetInAttack2Range(CreatureIdentity target)
    {
        return IsWithinTargetRange(target, attack2Range);
    }

    // =========================
    // ANIMATION MOVEMENT
    // =========================

    public void BeginAttack1Movement()
    {
        BeginAnimationMovement(IsAttacking1);
    }

    public void EndAttack1Movement()
    {
        EndAnimationMovement(IsAttacking1);
    }

    public void BeginWalkRepeatMovement()
    {
        BeginAnimationMovement(IsWalkingRepeat);
    }

    public void EndWalkRepeatMovement()
    {
        EndAnimationMovement(IsWalkingRepeat);
    }

    public void BeginChaseAgainMovement()
    {
        BeginAnimationMovement(IsChasingAgain);
    }

    public void EndChaseAgainMovement()
    {
        EndAnimationMovement(IsChasingAgain);
    }

    public void BeginRepositionMovement()
    {
        BeginAnimationMovement(IsRepositioning);
    }

    public void EndRepositionMovement()
    {
        EndAnimationMovement(IsRepositioning);
    }

    public void BeginReturnAgainMovement()
    {
        BeginAnimationMovement(IsReturningAgain);
    }

    public void EndReturnAgainMovement()
    {
        EndAnimationMovement(IsReturningAgain);
    }

    // =========================
    // ATTACK
    // =========================

    public void MoveInAttackDirection(Vector2 direction)
    {
        MoveInDirection(direction, attack1JumpSpeed);
    }

    public void BeginAttack1Hitbox()
    {
        if (stateManager.CurrentState != attackState)
            return;

        slimeAttackHitbox?.EnableHitbox();
    }

    public void EndAttack1Hitbox()
    {
        slimeAttackHitbox?.DisableHitbox();
    }

    public void BeginAttack2Hitbox()
    {
        if (stateManager.CurrentState != attack2State)
            return;

        slimeAttack2Hitbox?.EnableHitbox();
    }

    public void EndAttack2Hitbox()
    {
        slimeAttack2Hitbox?.DisableHitbox();
    }

    public void DisableAllAttackHitboxes()
    {
        slimeAttackHitbox?.DisableHitbox();
        slimeAttack2Hitbox?.DisableHitbox();
    }

    public void StartAttack1Cooldown()
    {
        float randomCooldown = Random.Range(
            minAttack1Cooldown,
            maxAttack1Cooldown
        );

        nextAttack1Time = Time.time + randomCooldown;
    }

    // =========================
    // ATTACK 2 FACING
    // =========================

    protected override void OnFacingChanged(bool faceLeft)
    {
        if (slimeAttack2Hitbox == null)
            return;

        Transform rootTransform = enemyRoot != null
            ? enemyRoot.transform
            : transform;

        Vector3 localPosition = attack2HitboxRootLocalPosition;

        localPosition.x = Mathf.Abs(attack2HitboxRootLocalPosition.x)
                         * (faceLeft ? -1f : 1f);

        slimeAttack2Hitbox.transform.position =
            rootTransform.TransformPoint(localPosition);
    }

    // =========================
    // REPOSITION
    // =========================

    public bool IsTargetYMisalignedForAttack2(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float yDifference = Mathf.Abs(
            target.TargetPosition.y - rb.position.y
        );

        return yDifference > repositionYThreshold;
    }

    public Vector2 GetRepositionDestination(CreatureIdentity target)
    {
        Vector2 targetPosition = target.TargetPosition;

        float deltaX = targetPosition.x - rb.position.x;
        float side;

        if (Mathf.Abs(deltaX) > 0.01f)
        {
            // Slime đang bên trái Player: giữ vị trí bên trái.
            // Slime đang bên phải Player: giữ vị trí bên phải.
            side = deltaX > 0 ? -1f : 1f;
        }
        else
        {
            // Nếu đang gần như trùng trục X, chọn phía theo hướng quay hiện tại.
            side = spriteRenderer != null && spriteRenderer.flipX
                ? 1f
                : -1f;
        }

        return new Vector2(
            targetPosition.x + side * repositionHorizontalOffset,
            targetPosition.y
        );
    }

    public void MoveTowardsRepositionPosition(Vector2 destination)
    {
        MoveTowardsPosition(destination, repositionSpeed, repositionArrivalDistance);
    }
}
