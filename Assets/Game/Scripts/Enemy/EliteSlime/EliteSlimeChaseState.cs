using UnityEngine;

public class EliteSlimeChaseState : IState
{
    private readonly EliteSlimeMovement movement;

    private Vector2 chaseDirection;

    public EliteSlimeChaseState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Chase State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        // Xác định hướng đến mục tiêu một lần khi vào State.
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

        movement.Chase(chaseDirection);
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Elite Slime Chase State");
    }
}
