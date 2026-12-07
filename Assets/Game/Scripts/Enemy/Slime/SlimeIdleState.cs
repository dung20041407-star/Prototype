using UnityEngine;

public class SlimeIdleState : IState
{
    private readonly SlimeMovement movement;

    public SlimeIdleState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Idle State");
        if (!movement.IsAnimationFinished)
            return;

        if (movement.CurrentTarget != null)
        {
            movement.ToChase();
            return;
        }
        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (movement.IsAnimationFinished)
        {
            movement.ToWalk();
        }
    }

    public void FixedExecute()
    {
    }

    public void Exit()
    {
        Debug.Log("Exit Slime Idle State");
    }
}