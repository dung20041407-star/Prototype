using UnityEngine;
using UnityEngine.InputSystem;

public class RestState : IState
{
    private readonly Movement movement;
    public RestState(Movement movement)
    {
        this.movement = movement; 
    }
    public void Enter()
    {
        Debug.Log("Enter Rest State");
    }

    public void Execute()
    {
        if (movement.IsMoving)
        {
            movement.RestPanelUI.CloseCreatureInventory();
            movement.RestPanelUI.Close();
            movement.LevelUpPanelUI.Close();
            movement.EquipmentButtonUI.Close();
            movement.AdvancedMaterialButtonUI.Close();
        }
    }

    public void Exit()
    {
        Debug.Log("Exit Rest State");
    }

    public void FixedExecute()
    {
        movement.StopMovement();
    }
}
