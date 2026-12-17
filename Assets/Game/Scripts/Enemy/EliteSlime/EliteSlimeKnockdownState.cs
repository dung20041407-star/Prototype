using UnityEngine;

public class EliteSlimeKnockdownState : IState
{
    private readonly EliteSlimeMovement movement;

    private bool hasShownInteraction;
    private bool hasLoggedWaiting;

    public EliteSlimeKnockdownState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("[Elite Slime Knockdown] Enter");

        movement.StopMovement();
        movement.SetAnimationFinished(false);

        hasShownInteraction = false;
        hasLoggedWaiting = false;

        movement.PlayKnockdownAnimation();
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
        {
            if (!hasLoggedWaiting)
            {
                Debug.Log("[Elite Slime Knockdown] Waiting for animation to finish...");
                hasLoggedWaiting = true;
            }

            return;
        }

        if (hasShownInteraction)
            return;

        Debug.Log("[Elite Slime Knockdown] Animation finished. Showing interactions.");

        hasShownInteraction = true;
        movement.ShowKnockdownInteraction();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("[Elite Slime Knockdown] Exit");
    }
}
