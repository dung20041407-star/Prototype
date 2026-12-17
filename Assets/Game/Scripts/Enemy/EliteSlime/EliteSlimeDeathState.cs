using UnityEngine;

public class EliteSlimeDeathState : IState
{
    private readonly EliteSlimeMovement movement;
    private bool isDestroyRequested;

    public EliteSlimeDeathState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Death State");

        isDestroyRequested = false;

        movement.StopMovement();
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
    }
}
