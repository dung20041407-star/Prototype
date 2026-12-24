using UnityEngine;

public class WolfIdleState : IState
{
    private readonly WolfMovement movement;
    private float idleEndTime;

    public WolfIdleState(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);
        idleEndTime = Time.time + movement.GetIdleDuration();
    }

    public void Execute()
    {
        if (movement.CurrentTarget != null)
        {
            movement.ToChase();
            return;
        }

        if (movement.ShouldReturnToPack)
        {
            movement.ToReturn();
            return;
        }

        if (Time.time >= idleEndTime)
            movement.ToWalk();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
    }
}
