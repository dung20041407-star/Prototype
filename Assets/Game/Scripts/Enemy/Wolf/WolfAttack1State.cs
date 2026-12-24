using UnityEngine;

public class WolfAttack1State : IState
{
    private readonly WolfMovement movement;
    private Vector2 attackDirection;

    public WolfAttack1State(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StartAttack1Cooldown();
        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAllAttackHitboxes();

        CreatureIdentity target = movement.CurrentTarget;
        if (target == null)
        {
            if (movement.ShouldReturnToPack)
                movement.ToReturn();
            else
                movement.ToIdle();

            return;
        }

        movement.FaceTarget(target);

        // Lock the lunge direction when the attack begins.
        // Do not track a moving target mid-lunge.
        attackDirection = (target.TargetPosition - movement.OwnerPosition).normalized;
        movement.StartAttack1Cooldown();
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            if (movement.ShouldReturnToPack)
                movement.ToReturn();
            else
                movement.ToIdle();

            return;
        }

        if (movement.IsTargetInAttackRange(target))
            movement.ToReadyToAttack();
        else
            movement.ToChase();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive || movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        // Animation events delimit the lunge window.
        movement.MoveInAttackDirection(attackDirection);
    }

    public void Exit()
    {
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
    }
}
