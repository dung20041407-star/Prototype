using UnityEngine;

public class CrystalBoarRollStopState : IState
{
    private readonly CrystalBoarMovement movement;

    private Vector2 stopDirection;
    private float initialSpeed;

    public CrystalBoarRollStopState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.SetAnimationFinished(false);

        movement.DisableAllAttackHitboxes();

        if (movement.HasHitTarget)
        {
            // Bounce backwards.
            stopDirection = -movement.RollDirection;

            initialSpeed = movement.RollBounceSpeed;
        }
        else
        {
            // Continue sliding forwards.
            stopDirection = movement.RollDirection;

            initialSpeed = movement.CurrentRollSpeed;
        }

        movement.MoveDuringRollStop(
            stopDirection,
            initialSpeed
        );
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.ResolveNextState();
    }

    public void FixedExecute()
    {
        if (movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        float progress = Mathf.Clamp01(movement.RollStopProgress * 2f);

        float currentSpeed = Mathf.Lerp(
            initialSpeed,
            0f,
            progress
        );

        movement.MoveDuringRollStop(
            stopDirection,
            currentSpeed
        );
    }

    public void Exit()
    {
        movement.StopMovement();
    }
}
