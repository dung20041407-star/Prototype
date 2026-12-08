using UnityEngine;

public class SlimeRepositionState : IState
{
    private readonly SlimeMovement movement;

    private Vector2 repositionDestination;

    public SlimeRepositionState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Reposition State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        // Lưu vị trí cần di chuyển tới.
        repositionDestination =
            movement.GetRepositionDestination(target);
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

        movement.ToReadyToAttack();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsRepositionPosition(
            repositionDestination
        );
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Slime Reposition State");
    }
}
