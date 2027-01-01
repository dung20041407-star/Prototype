using UnityEngine;

public class CraftingPanelButtonUI : MonoBehaviour
{
    [SerializeField] private GameObject EquipmentCraftingPanel;
    [SerializeField] private GameObject EquipmentRepairingPanel;
    [SerializeField] private GameObject DisassemblerPanel;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private BackpackRootUI backpackRoot;
    [SerializeField] private CraftingSystem craftingSystem;

    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject levelTab;

    private void OnEnable() => levelTab.SetActive(SaveSystem.Instance.UseLevelGear);

    public bool IsPanelOpen => gameObject.activeInHierarchy;

    public void Open()
    {
        if (SaveSystem.Instance.UseLevelGear) ToggleLevelPanel();
        else ToggleEquipmentCraftingButtonPanel();
    }
    public void Close() => backpackRoot.ClosePanel(gameObject);

    private void OnDisable()
    {
        if (craftingSystem != null) craftingSystem.ClearSelectedRecipe();
    }

    public void ToggleLevelPanel()
    {
        if (SaveSystem.Instance.UseLevelGear)
            ShowTab(levelPanel, BackpackMode.LevelEquipment);
    }

    public void ToggleEquipmentCraftingButtonPanel() =>
        ShowTab(EquipmentCraftingPanel, BackpackMode.None);

    public void ToggleEquipmentRepairingPanel() =>
        ShowTab(EquipmentRepairingPanel, BackpackMode.TransferToRepair);

    public void TogglePotionCraftingButtonPanel() =>
        ShowTab(null, BackpackMode.TransferToHealingPotion);

    public void ToggleDisassemblerPanel() =>
        ShowTab(DisassemblerPanel, BackpackMode.TransferToDisassembler);

    public void ToggleUpgradePanel() =>
        ShowTab(upgradePanel, BackpackMode.UpgradeEquipment);

    private void ShowTab(GameObject tab, BackpackMode mode)
    {
        craftingSystem.ClearSelectedRecipe();
        EquipmentCraftingPanel.SetActive(tab == EquipmentCraftingPanel);
        EquipmentRepairingPanel.SetActive(tab == EquipmentRepairingPanel);
        DisassemblerPanel.SetActive(tab == DisassemblerPanel);
        upgradePanel.SetActive(tab == upgradePanel);
        levelPanel.SetActive(tab == levelPanel);
        backpackRoot.Show(gameObject, mode);
    }
}
