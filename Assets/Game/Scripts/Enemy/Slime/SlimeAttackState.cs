using UnityEngine;

public class SlimeAttackState : IState
{
    private readonly SlimeMovement movement;

    private Vector2 attackDestination;

    public SlimeAttackState(SlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Slime Attack 1 State");

        movement.StopMovement();
        movement.SetAnimationFinished(false);
        movement.DisableAllAttackHitboxes();

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        attackDestination = target.transform.position;
        movement.StartAttack1Cooldown();

        Debug.Log(
            $"[Slime Attack1] Destination Captured: {attackDestination}"
        );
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
        if (!movement.IsAnimationMovementActive ||
            movement.IsAnimationFinished)
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTowardsAttackPosition(attackDestination);
    }

    public void Exit()
    {
        movement.StopMovement();
        movement.DisableAllAttackHitboxes();
        Debug.Log("Exit Slime Attack 1 State");
    }
}