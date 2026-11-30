using UnityEngine;

public class RestToIdleState : IState
{
    private readonly Movement movement;

    public RestToIdleState(Movement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Rest To Idle State");
        movement.StopMovement();
        movement.SetRestToIdleAnimationFinished(false);
    }

    public void Execute()
    {
        if (movement.IsRestToIdleAnimationFinished)
        {
            movement.ToIdle();
        }
    }

    public void Exit()
    {
        Debug.Log("Exit Rest To Idle State");
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }
}
