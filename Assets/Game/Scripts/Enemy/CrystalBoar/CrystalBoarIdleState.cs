using UnityEngine;

public class CrystalBoarIdleState : IState
{
    private readonly CrystalBoarMovement movement;

    private float idleEndTime;

    public CrystalBoarIdleState(CrystalBoarMovement movement)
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
