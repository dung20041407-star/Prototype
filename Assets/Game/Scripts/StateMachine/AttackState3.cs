using UnityEngine;

public class AttackState3 : IState
{
    private readonly Movement movement;

    public AttackState3(Movement movement)
    {
        this.movement = movement;
    }

    public void Enter()
    {
        StartAttackCycle();
        movement.SetDamageScale(0.2f);
    }

    public void Execute()
    {
        if (movement.IsAttackPhaseFinished)
        {
            if (movement.WantsAttack && !movement.IsMoving)
            {
                movement.ToAttack4();
                return;
            }
        }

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

        movement.ToIdle();
    }

    private void StartAttackCycle()
    {
        movement.SetAttackPhaseFinished(false);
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
