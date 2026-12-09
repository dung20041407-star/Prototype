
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

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.ToChase();
            return;
        }

        if (movement.NeedsToReturn)
        {
            movement.ToReturn();
            return;
        }

        movement.ToWalk();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("Exit Slime Idle State");
    }
}