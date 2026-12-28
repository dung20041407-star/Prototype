public class CrystalBoarReturnState : IState
{
    private readonly CrystalBoarMovement movement;

    public CrystalBoarReturnState(CrystalBoarMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (movement.CurrentTarget != null)
        {
            movement.ToChase();
            return;
        }

        if (!movement.ShouldReturnToPack)
            movement.ToIdle();
    }

    public void FixedExecute()
    {
        if (movement.ShouldReturnToPack)
            movement.MoveTowardsPackAnchor();
        else
            movement.StopMovement();
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
