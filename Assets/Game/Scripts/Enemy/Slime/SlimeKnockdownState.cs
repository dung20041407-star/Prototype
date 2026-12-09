using UnityEngine;

public class SlimeKnockdownState : IState
{
    private readonly SlimeMovement movement;

    private bool hasShownInteraction;
    private bool hasLoggedWaiting;

    public SlimeKnockdownState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("[Knockdown] Enter");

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
                Debug.Log("[Knockdown] Waiting for animation to finish...");
                hasLoggedWaiting = true;
            }

            return;
        }

        if (hasShownInteraction)
            return;

        Debug.Log("[Knockdown] Animation finished. Showing interactions.");

        hasShownInteraction = true;
        movement.ShowKnockdownInteraction();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("[Knockdown] Exit");
    }
}