public class WolfReadyToAttackState : IState
{
    private readonly WolfMovement movement;

    public WolfReadyToAttackState(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.FaceTargetForAttack2(movement.CurrentTarget);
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

        // Wait until Attack2 cooldown is finished.
        if (!movement.IsAttack2CooldownReady)
        {
            return;
        }

        // Attack1
        if (movement.CanAttack1(target))
        {
            movement.ToAttack1();
            return;
        }

        // Attack2 or Reposition
        if (movement.IsTargetNearEnoughForAttack2(target))
        {
            if (!movement.IsAttack2Aligned(target) ||
                !movement.IsTargetInAttack2Range(target))
            {
                if (movement.ShouldChaseInsteadOfReposition(target))
                {
                    movement.ToChase();
                }
                else
                {
                    movement.ToReposition();
                }

                return;
            }

            if (movement.CanAttack2(target))
                movement.ToAttack2();

            return;
        }

        // Chase when outside attack range.
        if (!movement.IsTargetInAttackRange(target))
        {
            movement.ToChase();
        }
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
    }
}
