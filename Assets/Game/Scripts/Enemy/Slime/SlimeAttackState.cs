using UnityEngine;

public class SlimeAttackState : IState
{
    private readonly SlimeMovement movement;

    private Vector2 attackDirection;

    public SlimeAttackState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Attack 1 State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAllAttackHitboxes();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        // Capture attack direction at the beginning.
        attackDirection = (
            (Vector2)target.transform.position -
            (Vector2)movement.transform.position
        ).normalized;

        movement.StartAttack1Cooldown();

        Debug.Log(
            $"[Slime Attack1] Direction Captured: {attackDirection}"
        );
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.StopMovement();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        if (movement.IsTargetInAttackRange(target))
        {
            movement.ToReadyToAttack();
            return;
        }

        movement.ToChase();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveInAttackDirection(attackDirection);
    }

    public void Exit()
    {
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();

        Debug.Log("Exit Slime Attack 1 State");
    }
}