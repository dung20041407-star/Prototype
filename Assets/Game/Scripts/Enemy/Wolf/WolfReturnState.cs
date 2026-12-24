public class WolfReturnState : IState
{
    private readonly WolfMovement movement;

    public WolfReturnState(WolfMovement movement)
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
        {
            movement.ToIdle();
        }
    }

    public void FixedExecute()
    {
        if (movement.ShouldReturnToPack)
        {
            movement.MoveTowardsWolfPackAnchor();
        }
        else
        {
            movement.StopMovement();
        }
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
