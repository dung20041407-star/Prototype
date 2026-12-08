using UnityEngine;

public class SlimeReturnState : IState
{
    private readonly SlimeMovement movement;

    public SlimeReturnState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Return State");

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

        // Chưa hoàn thành Return, tiếp tục chu kỳ.
        movement.ToReturnAgain();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive || movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsPackAnchor();
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Slime Return State");
    }
}
