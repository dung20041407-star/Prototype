using UnityEngine;

public class EliteSlimeChaseState : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeChaseState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Chase State");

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

        if (target == null)
        {
            movement.StopMovement();
            return;
        }

        movement.Chase(target);
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Elite Slime Chase State");
    }
}
