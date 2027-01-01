using UnityEngine;
using UnityEngine.InputSystem;
public class IdleState : IState
{
    private readonly Movement movement;

    public IdleState(Movement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        movement.StopMovement();
    }

    public void Execute()
    {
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
            switch (movement.EquipmentManager.currentWeaponState)
            {
                case WeaponHandState.Blunt:
                    movement.ToAttack();
                    break;

                case WeaponHandState.Sharp:
                    movement.ToAttack2();
                    break;
            }

            return;
        }
        if (movement.HealRequested)
        {
            movement.Heal();
            return;
        }
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }

    public void Exit()
    {
        movement.ClearAttackRequest();
    }
}
