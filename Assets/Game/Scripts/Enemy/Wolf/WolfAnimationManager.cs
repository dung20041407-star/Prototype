using UnityEngine;

public class WolfAnimationManager : CreatureAnimationManagerBase
{
    [SerializeField] private WolfMovement movement;

    protected override CreatureMovementBase Movement => movement;

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsChasing = Animator.StringToHash("isChasing");
    private static readonly int IsReturning = Animator.StringToHash("isReturning");
    private static readonly int IsReadyToAttack = Animator.StringToHash("isReadyToAttack");
    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int DeadTrigger = Animator.StringToHash("Dead");
    private static readonly int KnockdownTrigger = Animator.StringToHash("Knockdown");

    protected override void Awake()
    {
        base.Awake();

        if (movement == null)
        {
            CreatureIdentity identity = GetComponentInParent<CreatureIdentity>();
            if (identity != null)
                movement = identity.GetComponentInChildren<WolfMovement>(true);
        }
    }

    // Wolf uses looping locomotion and has no WalkRepeat or ChaseAgain.
    // Do not call the base implementation: it writes those unused parameters.
    protected override void UpdateMovementAnimation()
    {
        animator.SetBool(IsIdle, movement.IsIdle);
        animator.SetBool(IsWalking, movement.IsWalking);
        animator.SetBool(IsChasing, movement.IsChasing || movement.IsRepositioning);
        animator.SetBool(IsReturning, movement.IsReturning);
        animator.SetBool(IsReadyToAttack, movement.IsReadyToAttack);
        animator.SetBool(IsAttacking1, movement.IsAttacking1);
        animator.SetBool(IsAttacking2, movement.IsAttacking2);
    }

    // Attack1 animation events

    public void OnAttack1MovementStart()
    {
        movement?.BeginAttack1Movement();
    }

    public void OnAttack1MovementEnd()
    {
        movement?.EndAttack1Movement();
    }

    public void BeginAttack1Hitbox()
    {
        movement?.BeginAttack1Hitbox();
    }

    public void EndAttack1Hitbox()
    {
        movement?.EndAttack1Hitbox();
    }

    public void OnAttack1AnimationFinished()
    {
        if (movement == null || !movement.IsAttacking1)
            return;

        movement.EndAttack1Movement();
        movement.EndAttack1Hitbox();
        base.OnAnimationFinished();
    }

    // Attack2 animation events

    public void BeginAttack2Hitbox()
    {
        movement?.BeginAttack2Hitbox();
    }

    public void EndAttack2Hitbox()
    {
        movement?.EndAttack2Hitbox();
    }

    public void OnAttack2AnimationFinished()
    {
        if (movement == null || !movement.IsAttacking2)
            return;

        movement.EndAttack2Hitbox();
        base.OnAnimationFinished();
    }

    // Clear the other terminal trigger so two hits in the same frame cannot
    // leave a pending Knockdown trigger after Death has started.
    public void TriggerDeath()
    {
        if (animator == null)
            return;

        animator.ResetTrigger(KnockdownTrigger);
        base.PlayDeadAnimation();
    }

    public void TriggerKnockdown()
    {
        if (animator == null)
            return;

        animator.ResetTrigger(DeadTrigger);
        base.PlayKnockdownAnimation();
    }

    // State-checked terminal events avoid a late attack event finishing Death.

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

