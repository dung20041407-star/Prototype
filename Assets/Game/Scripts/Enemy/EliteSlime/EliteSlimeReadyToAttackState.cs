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

        CreatureIdentity target = movement.CurrentTarget;

        if (target != null)
        {
            movement.FaceTarget(target);
        }
    }

    public void Execute()
    {
        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
        {
            movement.ToIdle();
            return;
        }

        bool inAttack1Range =
            movement.IsTargetInAttackRange(target);

        bool inAttack2Range =
            movement.IsTargetInAttack2Range(target);

        bool inAttack3Cone =
            movement.IsTargetInAttack3Cone(target);

        // Ưu tiên Attack 3:
        // Cả Attack 1, Attack 2 và Attack 3 đều phải hết cooldown.
        if (inAttack3Cone &&movement.IsAttack3CooldownReady)
        {
            movement.ToAttack3();
            return;
        }

        // Ưu tiên Attack 1 nếu hết cooldown và mục tiêu trong tầm.
        if (inAttack1Range && movement.IsAttack1CooldownReady)
        {
            movement.ToAttack1();
            return;
        }

        // Trong tầm Attack 2.
        if (inAttack2Range)
        {
            if (movement.IsAttack2CooldownReady)
            {
                movement.ToAttack2();
            }

            return;
        }

        // Ngoài tầm Attack 2:
        // Chỉ Chase khi cooldown Attack 2 đã kết thúc.
        if (movement.IsAttack2CooldownReady)
        {
            movement.ToChase();
        }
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
