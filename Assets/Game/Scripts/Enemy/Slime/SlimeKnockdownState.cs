using UnityEngine;
public class SlimeKnockdownState : IState
{
    private readonly SlimeMovement movement;

    public SlimeKnockdownState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Knockdown State");

        movement.StopMovement();
        movement.PlayKnockdownAnimation();
    }

    public void Execute()
    {

    }

    public void FixedExecute()
    {
    }

    public void Exit()
    {
    }
}
