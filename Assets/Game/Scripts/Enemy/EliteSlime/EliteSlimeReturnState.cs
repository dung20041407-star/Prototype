using UnityEngine;

public class EliteSlimeReturnState : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeReturnState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Return State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.StopMovement();

        // Combat luôn được ưu tiên.
        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.ToChase();
            return;
        }

        // Đã quay vào Inner Radius.
        if (!movement.NeedsToReturn)
        {
            movement.ToIdle();
            return;
        }

        // Chưa hoàn thành Return:
        // Tiếp tục chu kỳ animation Return.
        movement.SetAnimationFinished(false);
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsPackAnchor();
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Elite Slime Return State");
    }
}