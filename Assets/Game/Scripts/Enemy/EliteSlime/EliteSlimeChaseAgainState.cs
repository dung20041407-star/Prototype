using UnityEngine;

public class EliteSlimeChaseAgainState : IState
{
    private readonly EliteSlimeMovement movement;

    private Vector2 chaseDirection;

    public EliteSlimeChaseAgainState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Chase Again State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            chaseDirection = (
                target.TargetPosition - movement.OwnerPosition
            ).normalized;
        }
        else
        {
            chaseDirection = Vector2.zero;
        }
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

        movement.Chase(chaseDirection);
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Elite Slime Chase Again State");
    }
}
