using UnityEngine;

public class PotionPanelUI : MonoBehaviour
{
    [SerializeField] private bool isPanelOpen;
    [SerializeField] private GameObject potionCraftingPanel;
    [SerializeField] private GameObject backpackPanel;
    [SerializeField] private GameObject equipmentInventoryPanel;
    [SerializeField] private BackpackUI backpackUI;
    [SerializeField] private AvatarButtonUI avatarButtonUI;
    public bool IsPanelOpen => isPanelOpen;

    public void Close()
    {
        isPanelOpen = false;
        potionCraftingPanel.SetActive(false);
        backpackPanel.SetActive(false);
    }

    public void Open()
    {
        avatarButtonUI.Close();
        isPanelOpen = true;
        backpackUI.SetMode(BackpackMode.TransferToHealingPotion);
        potionCraftingPanel.SetActive(true);
        backpackPanel.SetActive(true);
    }
}
