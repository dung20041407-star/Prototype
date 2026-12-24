using UnityEngine;

public class WolfWalkState : IState
{
    private readonly WolfMovement movement;
    private Vector2 moveDirection;
    private float walkEndTime;

    public WolfWalkState(WolfMovement movement)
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

        // The animation loops until the wander timer expires.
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
