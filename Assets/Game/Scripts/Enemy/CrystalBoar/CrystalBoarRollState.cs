using UnityEngine;

public class CrystalBoarRollState : IState
{
    private readonly CrystalBoarMovement movement;

    private float rollEndTime;

    public CrystalBoarRollState(
        CrystalBoarMovement movement
    )
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.SetAnimationFinished(false);

        movement.InitializeRoll();

        movement.StartRollCooldown();

        rollEndTime = Time.time + movement.RollDuration;

        movement.BeginRollHitbox();
    }

    public void Execute()
    {
        if (movement.CurrentTarget == null)
        {
            movement.ToRollStop(false);
            return;
        }

        if (Time.time >= rollEndTime)
        {
            movement.ToRollStop(false);
        }
    }

    public void FixedExecute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null || Time.time >= rollEndTime)
        {
            movement.ToRollStop(false);
            return;
        }

        movement.UpdateRollMovement(target);
    }

    public void Exit()
    {
        movement.EndRollHitbox();
    }
}
