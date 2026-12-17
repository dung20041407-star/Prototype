using UnityEngine;

public class EliteSlimeReadyToAttackState : IState
{
    private readonly EliteSlimeMovement movement;

    public EliteSlimeReadyToAttackState(EliteSlimeMovement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        Debug.Log("Enter Elite Slime Ready To Attack State");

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

        // Mục tiêu ra khỏi tầm đánh.
        if (!movement.IsTargetInAttackRange(target))
        {
            movement.ToChase();
            return;
        }

        // Cooldown đã sẵn sàng: thực hiện Attack 1.
        if (movement.IsAttack1CooldownReady)
        {
            movement.ToAttack1();
            return;
        }

        // Cooldown chưa kết thúc: tiếp tục chờ.
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        Debug.Log("Exit Elite Slime Ready To Attack State");
    }
}
