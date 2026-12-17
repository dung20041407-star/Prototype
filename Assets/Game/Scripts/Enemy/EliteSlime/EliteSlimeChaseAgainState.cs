using UnityEngine;

public class EliteSlimeChaseAgainState : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeChaseAgainState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Chase Again State");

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

        movement.ToChase();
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

        Debug.Log("Exit Elite Slime Chase Again State");
    }
}
