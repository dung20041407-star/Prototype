public class CrystalBoarRollStartState : IState
{
    private readonly CrystalBoarMovement movement;

    public CrystalBoarRollStartState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.SetAnimationFinished(false);

        movement.DisableAllAttackHitboxes();

        movement.ChaseTarget(movement.CurrentTarget);
    }

    public void Execute()
    {
        if (movement.CurrentTarget == null)
        {
            movement.ResolveNextState();
            return;
        }

        if (movement.IsAnimationFinished)
            movement.ToRoll();
    }

    public void FixedExecute()
    {
        movement.ChaseTarget(movement.CurrentTarget);
    }

    public void Exit()
    {
    }
}