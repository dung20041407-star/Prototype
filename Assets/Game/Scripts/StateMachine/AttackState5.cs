using UnityEngine;

public class AttackState5 : IState
{
    private readonly Movement movement;

    public AttackState5(Movement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        StartAttackCycle();
        movement.SetDamageScale(0.45f);
    }

    public void Execute()
    {
        if (!movement.IsAttackAnimationFinished)
            return;

        if (movement.IsMoving)
        {
            if (movement.IsMovingFast)
                movement.ToRun();
            else
                movement.ToWalk();

            return;
        }

        if (movement.WantsAttack)
        {
            if (movement.EquipmentManager.currentWeaponState == WeaponHandState.Sharp)
                movement.ToAttack2();
            else
                movement.ToAttack();

            return;
        }

        movement.ToIdle();
    }

    private void StartAttackCycle()
    {
        movement.SetAttackAnimationFinished(false);
    }

    public void FixedExecute() 
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.ClearAttackRequest();
        movement.ResetDamageScale();
    }
}
