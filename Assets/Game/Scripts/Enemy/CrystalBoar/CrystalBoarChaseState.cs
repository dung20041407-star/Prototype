using UnityEngine;

public class CrystalBoarChaseState : IState
{
    private readonly CrystalBoarMovement movement;

    private float chaseStartTime;
    private CreatureIdentity chaseTarget;

    public CrystalBoarChaseState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);

        chaseTarget = movement.CurrentTarget;
        chaseStartTime = Time.time;
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ResolveNextState();
            return;
        }

        if (target != chaseTarget)
        {
            chaseTarget = target;
            chaseStartTime = Time.time;
        }

        // Melee combat.
        if (movement.IsTargetInAttackRange(target))
        {
            chaseStartTime = Time.time;

            if (!movement.IsAttackAligned(target))
            {
                movement.ToReposition();
                return;
            }

            if (movement.CanAttack(target))
            {
                movement.ToAttack();
                return;
            }

            // Wait for attack cooldown.
            return;
        }

        // Rolling combat.
        float chaseDuration =
            Time.time - chaseStartTime;

        if (chaseDuration >= movement.RollChaseDelay &&
            movement.CanRoll(target))
        {
            movement.ToRollStart();
        }
    }

    public void FixedExecute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null ||
            movement.IsTargetInAttackRange(target))
        {
            movement.StopMovement();
            return;
        }

        movement.ChaseTarget(target);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
