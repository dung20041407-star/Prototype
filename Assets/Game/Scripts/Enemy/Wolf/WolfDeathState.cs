using UnityEngine;

public class WolfDeathState : IState
{
    private readonly WolfMovement movement;
    private bool isDestroyRequested;

    public WolfDeathState(WolfMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        isDestroyRequested = false;
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
        movement.SetAnimationFinished(false);
        movement.PlayDeadAnimation();
    }

    public void Execute()
    {
        if (isDestroyRequested || !movement.IsAnimationFinished)
            return;

        isDestroyRequested = true;
        Object.Destroy(movement.EnemyRoot);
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
