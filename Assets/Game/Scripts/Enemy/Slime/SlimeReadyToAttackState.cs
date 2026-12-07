using UnityEngine;

public class SlimeReadyToAttackState : IState
{
    private readonly SlimeMovement movement;

    public SlimeReadyToAttackState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Ready To Attack State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        if (movement.IsTargetInAttack2Range(target))
        {
            movement.ToAttack2();
            return;
        }

        if (movement.IsAttack1CooldownReady && movement.IsTargetInAttack1Range(target))
        {
            movement.ToAttack();
            return;
        }

        movement.ToChase();
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("Exit Slime Ready To Attack State");
    }
}