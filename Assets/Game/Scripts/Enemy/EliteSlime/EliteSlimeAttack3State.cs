using UnityEngine;

public class EliteSlimeAttack3State : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeAttack3State(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Attack 3 State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAllAttackHitboxes();
        movement.FaceTarget(movement.CurrentTarget);
        movement.StartAttack3Cooldown();
        movement.ResetAttack1Cooldown();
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

        if (movement.IsTargetInAttackRange(target) ||
            movement.IsTargetInAttack2Range(target))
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

        Debug.Log("Exit Elite Slime Attack 3 State");
    }
}