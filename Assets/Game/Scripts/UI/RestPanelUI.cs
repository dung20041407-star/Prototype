using UnityEngine;

public class RestPanelUI : MonoBehaviour
{
    [SerializeField] private bool isPanelOpen;
    [SerializeField] private GameObject restPanel;
    [SerializeField] private Movement movement;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;
    [SerializeField] private EquipmentButtonUI equipmentButtonUI;
    [SerializeField] private AdvancedMaterialButtonUI advancedMaterialButtonUI;

    public bool IsPanelOpen => isPanelOpen;

    public void Open()
    {
        if (isPanelOpen) return;
        if (levelUpPanelUI.IsPanelOpen)
            levelUpPanelUI.Close();
        if(equipmentButtonUI.IsPanelOpen)
            equipmentButtonUI.Close();
        if(advancedMaterialButtonUI.IsPanelOpen)
            advancedMaterialButtonUI.Close();
        isPanelOpen = true;
        restPanel.SetActive(true);

        movement.ToRest();
    }
    public void Close()
    {
        isPanelOpen = false;
        restPanel.SetActive(false);

        CheckRestState();
    }
    public void OpenLevelUpPanel()
    {
        PersistentCanvas.Instance.LevelUpPanelUI.Open();
        Close();
    }
    public void OpenEquipmentPanel()
    {
        PersistentCanvas.Instance.EquipmentButtonUI.Open();
        Close();
    }
    public void OpenAdvancedMaterialPanel()
    {
        PersistentCanvas.Instance.AdvancedMaterialButtonUI.Open();
        Close();
    }
    public void CheckRestState()
    {
        if (isPanelOpen || levelUpPanelUI.IsPanelOpen)
            return;

        if (movement.IsResting)
            movement.ToRestToIdle();
    }
}
