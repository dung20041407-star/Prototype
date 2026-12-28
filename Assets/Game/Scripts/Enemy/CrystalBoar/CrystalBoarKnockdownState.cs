public class CrystalBoarKnockdownState : IState
{
    private readonly CrystalBoarMovement movement;

    private bool hasShownInteraction;

    public CrystalBoarKnockdownState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        hasShownInteraction = false;

        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
        movement.SetAnimationFinished(false);

        movement.PlayKnockdownAnimation();
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished ||
            hasShownInteraction)
        {
            return;
        }

        hasShownInteraction = true;

        movement.ShowKnockdownInteraction();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.DisableAllAttackHitboxes();
    }
}
