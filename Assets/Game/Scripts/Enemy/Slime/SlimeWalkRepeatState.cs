using UnityEngine;

public class SlimeWalkRepeatState : IState
{
    private readonly SlimeMovement movement;
    private Vector2 moveDirection;

    public SlimeWalkRepeatState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Walk Repeat State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        moveDirection = Random.insideUnitCircle.normalized;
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

        if (Random.value < 0.5f)
            movement.ToIdle();
        else
            movement.ToWalk();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.Move(moveDirection);
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Slime Walk Repeat State");
    }
}
