public class CrystalBoarAttackState : IState
{
    private readonly CrystalBoarMovement movement;

    public CrystalBoarAttackState(CrystalBoarMovement movement)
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
            movement.ResolveNextState();
            return;
        }

        movement.FaceAttackTarget(target);

        movement.StartAttackCooldown();
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.ResolveNextState();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.StopMovement();
        movement.EndAttackHitbox();
    }
}
