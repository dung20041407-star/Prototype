using UnityEngine;

public class SlimeReturnAgainState : IState
{
    private readonly SlimeMovement movement;

    public SlimeReturnAgainState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Return Again State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.StopMovement();

        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.ToChase();
            return;
        }

        if (!movement.NeedsToReturn)
        {
            movement.ToIdle();
            return;
        }

        movement.ToReturn();
    }

    public void FixedExecute()
    {
        if (!movement.IsAnimationMovementActive || movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsPackAnchor();
    }

    public void Exit()
    {
        movement.StopMovement();

        Debug.Log("Exit Slime Return Again State");
    }
}
