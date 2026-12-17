using UnityEngine;

public class EliteSlimeAttack1State : IState
{
    private readonly EliteSlimeMovement movement;

    private Vector2 attackDirection;

    public EliteSlimeAttack1State(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Attack 1 State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAttack1Hitbox();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }
        movement.FaceTarget(target);

        attackDirection = (target.TargetPosition - movement.OwnerPosition).normalized;

        movement.StartAttack1Cooldown();

        Debug.Log($"[Elite Slime Attack1] Direction Captured: {attackDirection}");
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
        movement.DisableAttack1Hitbox();

        Debug.Log("Exit Elite Slime Attack 1 State");
    }
}
