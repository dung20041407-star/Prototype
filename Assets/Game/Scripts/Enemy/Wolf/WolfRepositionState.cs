using UnityEngine;

public class WolfRepositionState : IState
{
    private readonly WolfMovement movement;

    private CreatureIdentity repositionTarget;

    private float side;
    private float repositionStartTime;

    private bool warnedAtDestination;

    private bool HasTimedOut =>
        Time.time - repositionStartTime >=
        movement.MaxRepositionDuration;

    public WolfRepositionState(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);

        repositionTarget = null;
        warnedAtDestination = false;

        repositionStartTime = Time.time;

        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
            SelectSide(target);
    }

    private void SelectSide(CreatureIdentity target)
    {
        repositionTarget = target;

        side = movement.GetAttack2Side(target);

        warnedAtDestination = false;
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        // Lost target.
        if (target == null)
        {
            if (movement.ShouldReturnToPack)
                movement.ToReturn();
            else
                movement.ToIdle();

            return;
        }

        // Select a new side when the target changes.
        if (target != repositionTarget)
            SelectSide(target);

        // Abort if the target runs away.
        if (movement.ShouldAbortReposition(target))
        {
            movement.ToChase();
            return;
        }

        // Successfully aligned with target.
        if (movement.IsAttack2Aligned(target, side) &&
            movement.IsTargetInAttack2Range(target, side))
        {
            movement.FaceAttack2Side(side);
            movement.ToReadyToAttack();
            return;
        }

        // Stop reposition when the time limit is reached.
        if (HasTimedOut)
        {
            movement.StopMovement();

            movement.StartRepositionRetryCooldown();

            if (movement.IsTargetNearEnoughForAttack2(target))
            {
                movement.ToReadyToAttack();
            }
            else
            {
                movement.ToChase();
            }

            return;
        }

        Vector2 destination =
            movement.GetAttack2RepositionDestination(target, side);

        if (!warnedAtDestination &&
            movement.HasReachedRepositionDestination(destination))
        {
            warnedAtDestination = true;

            Debug.LogWarning(
                "[Wolf] Reposition reached its destination, " +
                "but Attack2 is not valid. Check Attack2 range, " +
                "hitbox positions, alignment tolerances " +
                "and OwnerPoint positions.",
                movement
            );
        }
    }

    public void FixedExecute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null ||
            target != repositionTarget ||
            HasTimedOut ||
            movement.ShouldAbortReposition(target))
        {
            movement.StopMovement();
            return;
        }

        if (movement.IsAttack2Aligned(target, side) &&
            movement.IsTargetInAttack2Range(target, side))
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsAttack2Reposition(target, side);
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}