using UnityEngine;

public class EliteSlimeIdleState : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeIdleState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Idle State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        // Combat luôn được ưu tiên.
        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.ToChase();
            return;
        }

        // Nếu cần trở về PackAnchor.
        if (movement.NeedsToReturn)
        {
            movement.ToReturn();
            return;
        }

        // Không có mục tiêu và không cần Return.
        movement.ToWalk();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("Exit Elite Slime Idle State");
    }
}