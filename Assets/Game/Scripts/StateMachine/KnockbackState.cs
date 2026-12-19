using UnityEngine;

public class KnockbackState : IState
{
    private readonly Movement movement;

    private Vector2 knockbackDirection;
    private float knockbackSpeed;
    private bool isKnockbackMovementStopped;

    public bool IsAnimationFinished { get; private set; }

    public KnockbackState(Movement movement)
    {
        this.movement = movement;
    }

    public void Prepare(Vector2 direction, float speed)
    {
        knockbackDirection = direction.normalized;
        knockbackSpeed = Mathf.Max(0f, speed);
        isKnockbackMovementStopped = false;
        IsAnimationFinished = false;
    }

    public void Enter()
    {
        movement.FaceKnockbackSource(knockbackDirection);
        IsAnimationFinished = false;
        isKnockbackMovementStopped = false;
        movement.StopMovement();
    }

    public void Execute()
    {
        if (!IsAnimationFinished)
            return;

        movement.ToIdle();
    }

    public void FixedExecute()
    {
        if (isKnockbackMovementStopped || IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.ApplyKnockbackVelocity(
            knockbackDirection,
            knockbackSpeed
        );
    }

    public void StopKnockbackMovement()
    {
        if (isKnockbackMovementStopped)
            return;

        isKnockbackMovementStopped = true;
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.StopMovement();
    }

    public void SetAnimationFinished(bool value)
    {
        IsAnimationFinished = value;
    }
}