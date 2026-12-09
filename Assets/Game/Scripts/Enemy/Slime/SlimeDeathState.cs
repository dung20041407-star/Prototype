using UnityEngine;

public class SlimeDeathState : IState
{
    private readonly SlimeMovement movement;
    private bool isDestroyRequested;

    public SlimeDeathState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Death State");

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
