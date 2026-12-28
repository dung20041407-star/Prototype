using UnityEngine;

public class CrystalBoarWalkState : IState
{
    private readonly CrystalBoarMovement movement;

    private Vector2 moveDirection;
    private float walkEndTime;

    public CrystalBoarWalkState(CrystalBoarMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);

        moveDirection = Random.insideUnitCircle.normalized;

        if (moveDirection.sqrMagnitude <= 0.0001f)
            moveDirection = Vector2.right;

        walkEndTime = Time.time + movement.GetWalkDuration();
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

        if (Time.time >= walkEndTime)
            movement.ToIdle();
    }

    public void FixedExecute()
    {
        movement.Move(moveDirection);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
