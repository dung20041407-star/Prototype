using UnityEngine;

public class SlimeAnimationManager : CreatureAnimationManagerBase
{
    [SerializeField] private SlimeMovement movement;

    protected override CreatureMovementBase Movement => movement;

    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int IsRepositioning = Animator.StringToHash("isRepositioning");
    private static readonly int IsReturningAgain = Animator.StringToHash("isReturningAgain");

    // Animator Parameters

    protected override void UpdateAttackAnimation()
    {
        animator.SetBool(IsAttacking1, movement.IsAttacking1);
        animator.SetBool(IsAttacking2, movement.IsAttacking2);
        animator.SetBool(IsRepositioning, movement.IsRepositioning);
    }

    protected override void UpdateReturnAnimation()
    {
        base.UpdateReturnAnimation();
        animator.SetBool(IsReturningAgain, movement.IsReturningAgain);
    }

    // Attack 1 Movement Events

    public void OnAttack1MovementStart()
    {
        movement.BeginAttack1Movement();
    }

    public void OnAttack1MovementEnd()
    {
        movement.EndAttack1Movement();
    }

    // Walk Repeat Movement Events

    public void OnWalkRepeatMovementStart()
    {
        movement.BeginWalkRepeatMovement();
    }

    public void OnWalkRepeatMovementEnd()
    {
        movement.EndWalkRepeatMovement();
    }

    // Chase Again Movement Events

    public void OnChaseAgainMovementStart()
    {
        movement.BeginChaseAgainMovement();
    }

    public void OnChaseAgainMovementEnd()
    {
        movement.EndChaseAgainMovement();
    }

    // Attack Hitbox Events

    public void BeginAttack1Hitbox()
    {
        movement.BeginAttack1Hitbox();
    }

    public void EndAttack1Hitbox()
    {
        movement.EndAttack1Hitbox();
    }

    public void BeginAttack2Hitbox()
    {
        movement.BeginAttack2Hitbox();
    }

    public void EndAttack2Hitbox()
    {
        movement.EndAttack2Hitbox();
    }

    // Reposition Movement Events

    public void OnRepositionMovementStart()
    {
        movement.BeginRepositionMovement();
    }

    public void OnRepositionMovementEnd()
    {
        movement.EndRepositionMovement();
    }

    // Return Again Movement Events

    public void OnReturnAgainMovementStart()
    {
        movement.BeginReturnAgainMovement();
    }

    public void OnReturnAgainMovementEnd()
    {
        movement.EndReturnAgainMovement();
    }
}