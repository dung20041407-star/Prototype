using UnityEngine;

public class CrystalBoarAnimationManager
    : CreatureAnimationManagerBase
{
    [SerializeField] private CrystalBoarMovement movement;

    protected override CreatureMovementBase Movement =>
        movement;

    private static readonly int Idle =
        Animator.StringToHash("isIdle");

    private static readonly int Walking =
        Animator.StringToHash("isWalking");

    private static readonly int Running =
        Animator.StringToHash("isRunning");

    private static readonly int Attacking =
        Animator.StringToHash("isAttacking");

    private static readonly int RollStarting =
        Animator.StringToHash("isRollStarting");

    private static readonly int Rolling =
        Animator.StringToHash("isRolling");

    private static readonly int RollStopping =
        Animator.StringToHash("isRollStopping");

    private static readonly int DeadTrigger =
        Animator.StringToHash("Dead");

    private static readonly int KnockdownTrigger =
        Animator.StringToHash("Knockdown");

    private static readonly int StopRollingState =
        Animator.StringToHash("StopRolling");

    private static readonly int RollHit =
        Animator.StringToHash("isRollHit");

    private static readonly int RollHitState =
        Animator.StringToHash("RollHit");

    protected override void Awake()
    {
        base.Awake();

        if (movement == null)
        {
            CreatureIdentity identity =
                GetComponentInParent<CreatureIdentity>();

            if (identity != null)
            {
                movement =
                    identity.GetComponentInChildren
                        <CrystalBoarMovement>(true);
            }
        }
    }

    protected override void UpdateMovementAnimation()
    {
        bool waiting = movement.IsWaitingForAttack;

        animator.SetBool(
            Idle,
            movement.IsIdle || waiting
        );

        animator.SetBool(
            Walking,
            movement.IsWalking
        );

        animator.SetBool(
            Running,
            (movement.IsChasing && !waiting) ||
            movement.IsReturning ||
            movement.IsRepositioning
        );

        animator.SetBool(
            Attacking,
            movement.IsAttacking
        );

        animator.SetBool(
            RollStarting,
            movement.IsRollStarting
        );

        animator.SetBool(
            Rolling,
            movement.IsRolling
        );

        animator.SetBool(
            RollStopping,
            movement.IsRollStopping &&
            !movement.HasHitTarget
        );

        animator.SetBool(
            RollHit,
            movement.IsRollStopping &&
            movement.HasHitTarget
        );
    }

    // =========================
    // ATTACK EVENTS
    // =========================

    public void BeginAttackHitbox()
    {
        movement?.BeginAttackHitbox();
    }

    public void EndAttackHitbox()
    {
        movement?.EndAttackHitbox();
    }

    public void OnAttackAnimationFinished()
    {
        if (movement == null || !movement.IsAttacking)
            return;

        movement.EndAttackHitbox();

        base.OnAnimationFinished();
    }

    // =========================
    // ROLL EVENTS
    // =========================

    public void OnRollStartAnimationFinished()
    {
        if (movement == null || !movement.IsRollStarting)
            return;

        base.OnAnimationFinished();
    }

    public void OnRollStopAnimationFinished()
    {
        if (movement == null || !movement.IsRollStopping)
            return;

        base.OnAnimationFinished();
    }

    public float RollStopProgress
    {
        get
        {
            if (animator == null)
                return 0f;

            AnimatorStateInfo info =
                animator.GetCurrentAnimatorStateInfo(0);

            if (info.shortNameHash != StopRollingState &&
                info.shortNameHash != RollHitState)
            {
                return 0f;
            }

            return Mathf.Clamp01(info.normalizedTime);
        }
    }

    // =========================
    // DEATH AND KNOCKDOWN
    // =========================

    public void TriggerDeath()
    {
        animator.ResetTrigger(KnockdownTrigger);

        UpdateMovementAnimation();

        base.PlayDeadAnimation();
    }

    public void TriggerKnockdown()
    {
        animator.ResetTrigger(DeadTrigger);

        UpdateMovementAnimation();

        base.PlayKnockdownAnimation();
    }

    public void OnKnockdownAnimationFinished()
    {
        if (movement != null && movement.IsKnockedDown)
            base.OnAnimationFinished();
    }

    public void OnDeathAnimationFinished()
    {
        if (movement != null && movement.IsDead)
            base.OnAnimationFinished();
    }
}
