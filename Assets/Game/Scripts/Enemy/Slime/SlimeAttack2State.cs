using UnityEngine;

public class SlimeAttack2State : IState
{
    private readonly SlimeMovement movement;

    public SlimeAttack2State(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Attack 2 State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAllAttackHitboxes();

        movement.FaceTarget(movement.CurrentTarget);
    }

    public void Execute()
    {
        if (!movement.IsAnimationFinished)
            return;

        movement.StopMovement();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        if (movement.IsTargetInAttackRange(target))
        {
            movement.ToReadyToAttack();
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
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
        Debug.Log("Exit Slime Attack 2 State");
    }
}
