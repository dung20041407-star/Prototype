using UnityEngine;

public class RestPanelUI : MonoBehaviour
{
    [SerializeField] private bool isPanelOpen;
    [SerializeField] private GameObject restPanel;
    [SerializeField] private Movement movement;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;

    public bool IsPanelOpen => isPanelOpen;

    public void Open()
    {
        if (isPanelOpen) return;
        if (levelUpPanelUI.IsPanelOpen)
            levelUpPanelUI.Close();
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
    public void CheckRestState()
    {
        if (isPanelOpen || levelUpPanelUI.IsPanelOpen)
            return;

        if (movement.IsResting)
            movement.ToRestToIdle();
    }
}
