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

        // Attack1 sẵn sàng: ưu tiên Attack1.
        if (movement.IsAttack1CooldownReady)
        {
            if (movement.IsTargetInAttack1Range(target))
            {
                movement.ToAttack();
                return;
            }

            movement.ToChase();
            return;
        }

        // Attack1 đang cooldown.
        // Trước tiên phải đủ gần để sử dụng Attack2.
        if (!movement.IsTargetInAttack2Range(target))
        {
            movement.ToChase();
            return;
        }

        // Nếu lệch trục Y quá nhiều, cần Reposition.
        if (movement.IsTargetYMisalignedForAttack2(target))
        {
            movement.ToReposition();
            return;
        }

        // Đã đủ thẳng hàng: sử dụng Attack2.
        movement.ToAttack2();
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