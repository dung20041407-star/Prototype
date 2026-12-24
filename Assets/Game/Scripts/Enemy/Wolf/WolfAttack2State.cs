public class WolfAttack2State : IState
{
    private readonly WolfMovement movement;

    public WolfAttack2State(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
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

        // Revalidate before consuming the cooldown and starting the bite.
        if (!movement.CanAttack2(target))
        {
            movement.ToReadyToAttack();
            return;
        }

        // Face once using the stable Rigidbody side, not the moving OwnerPoint.
        movement.FaceTargetForAttack2(target);
        movement.StartAttack2Cooldown();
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
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
    }
}
