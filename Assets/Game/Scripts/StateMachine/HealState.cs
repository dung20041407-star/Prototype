using UnityEngine;

public class HealState : IState
{
    private readonly Movement movement;

    public HealState(Movement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Heal State");

        movement.StopMovement();
        movement.SetHealAnimationFinished(false);
        movement.SetHealApplied(false);
    }

    public void Execute()
    {
        movement.StopMovement();
        if (movement.IsHealAnimationFinished)
        {
            movement.ToIdle();
        }
    }

    public void Exit()
    {
        Debug.Log("Exit Heal State");
    }

    public void FixedExecute() { }
}