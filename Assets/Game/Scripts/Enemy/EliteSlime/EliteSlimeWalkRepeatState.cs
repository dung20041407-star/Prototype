using UnityEngine;

public class EliteSlimeWalkRepeatState : IState
{
    private readonly EliteSlimeMovement movement;
    private Vector2 moveDirection;

    public EliteSlimeWalkRepeatState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Walk Repeat State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        moveDirection = Random.insideUnitCircle.normalized;
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        // Combat luôn được ưu tiên.
        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.ToChase();
            return;
        }

        // Nếu cần trở về PackAnchor.
        if (movement.NeedsToReturn)
        {
            movement.ToReturn();
            return;
        }

        // Tiếp tục di chuyển ngẫu nhiên.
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

        Debug.Log("Exit Elite Slime Walk Repeat State");
    }
}