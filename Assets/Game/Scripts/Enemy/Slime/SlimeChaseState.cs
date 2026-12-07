
using UnityEngine;

public class SlimeChaseState : IState
{
    private readonly SlimeMovement movement;

    public SlimeChaseState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Chase State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.StopMovement();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        if (movement.IsTargetInAttackRange(target))
        {
            movement.ToReadyToAttack();
            return;
        }

        movement.ToChaseAgain();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null ||
            movement.IsTargetInAttackRange(target))
        {
            movement.StopMovement();
            return;
        }

        movement.Chase(target);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
