using UnityEngine;

public class WolfChaseState : IState
{
    private readonly WolfMovement movement;

    private const float speedBoostDelay = 2f;
    private const float speedBoostAmount = 1f;

    private float chaseStartTime;

    public WolfChaseState(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);

        chaseStartTime = Time.time;
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            if (movement.ShouldReturnToPack)
                movement.ToReturn();
            else
                movement.ToIdle();

            return;
        }

        // Attack1 whenever possible.
        if (movement.CanAttack1(target))
        {
            movement.ToAttack1();
            return;
        }

        // Attack2 immediately when correctly aligned.
        if (movement.CanAttack2(target))
        {
            movement.ToAttack2();
            return;
        }

        // Continue chasing a moving target.
        if (movement.ShouldChaseInsteadOfReposition(target))
            return;

        // Enter ReadyToAttack for cooldown or reposition.
        if (movement.IsTargetInAttackRange(target))
        {
            movement.ToReadyToAttack();
        }
    }

    public void FixedExecute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null ||
            movement.CanAttack1(target) ||
            movement.CanAttack2(target))
        {
            movement.StopMovement();
            return;
        }

        if (movement.IsTargetInAttackRange(target) &&
            !movement.ShouldChaseInsteadOfReposition(target))
        {
            movement.StopMovement();
            return;
        }

        float chaseDuration = Time.time - chaseStartTime;

        float speedBonus = chaseDuration >= speedBoostDelay
            ? speedBoostAmount
            : 0f;

        movement.Chase(target, speedBonus);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
