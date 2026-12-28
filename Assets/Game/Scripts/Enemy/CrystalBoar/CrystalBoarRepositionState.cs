using UnityEngine;

public class CrystalBoarRepositionState : IState
{
    private readonly CrystalBoarMovement movement;

    private CreatureIdentity repositionTarget;

    private float side;
    private float repositionEndTime;

    public CrystalBoarRepositionState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);

        repositionTarget = movement.CurrentTarget;

        repositionEndTime =
            Time.time + movement.MaxRepositionDuration;

        if (repositionTarget != null)
        {
            side = movement.GetRepositionSide(
                repositionTarget
            );

            movement.FaceRepositionSide(side);
        }
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ResolveNextState();
            return;
        }

        if (target != repositionTarget)
        {
            movement.ToChase();
            return;
        }

        // Target escaped melee range.
        if (!movement.IsTargetInAttackRange(target))
        {
            movement.ToChase();
            return;
        }

        // Attack when correctly aligned.
        if (movement.CanAttack(target))
        {
            movement.ToAttack();
            return;
        }

        // Return to Chase when aligned but waiting
        // for the attack cooldown.
        if (movement.IsAttackAligned(target))
        {
            movement.ToChase();
            return;
        }

        // Stop attempting the current reposition.
        if (Time.time >= repositionEndTime)
        {
            movement.ToChase();
            return;
        }
    }

    public void FixedExecute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null ||
            target != repositionTarget ||
            !movement.IsTargetInAttackRange(target) ||
            movement.IsAttackAligned(target) ||
            Time.time >= repositionEndTime)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsReposition(target, side);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
