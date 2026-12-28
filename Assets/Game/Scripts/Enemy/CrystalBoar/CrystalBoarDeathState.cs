using UnityEngine;

public class CrystalBoarDeathState : IState
{
    private readonly CrystalBoarMovement movement;

    private bool isDestroyRequested;

    public CrystalBoarDeathState(
        CrystalBoarMovement movement
    )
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
        if (isDestroyRequested ||
            !movement.IsAnimationFinished)
        {
            return;
        }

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
