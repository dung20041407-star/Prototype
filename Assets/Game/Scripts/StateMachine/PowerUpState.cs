using UnityEngine;

public sealed class PowerUpState : IState
{
    public static readonly int AnimationHash = Animator.StringToHash("Base Layer.PowerUp");
    private static readonly int IdleHash = Animator.StringToHash("Base Layer.idle");
    private readonly Movement movement;
    private readonly Animator animator;
    private readonly System.Action finish;

    public PowerUpState(Movement movement, Animator animator, System.Action finish)
    {
        this.movement = movement;
        this.animator = animator;
        this.finish = finish;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.ClearAttackRequest();
        movement.ClearHealRequest();
        movement.ClearDashRequest();
        animator.speed = 1f;
        animator.Play(AnimationHash, 0, 0f);
        animator.Update(0f);
    }

    public void Execute()
    {
        movement.StopMovement();
        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (!animator.isActiveAndEnabled || state.fullPathHash != AnimationHash || state.normalizedTime >= 1f)
            finish();
    }

    public void FixedExecute() => movement.StopMovement();

    public void Exit()
    {
        if (animator.isActiveAndEnabled) animator.Play(IdleHash, 0, 0f);
    }
}
