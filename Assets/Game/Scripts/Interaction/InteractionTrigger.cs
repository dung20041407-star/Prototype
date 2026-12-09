using UnityEngine;

public enum InteractionType
{
    Crafting,
    EquipmentInventory,
    AdvancedMaterialInventory,
    PotionCrafting,
    LevelUp,
    Rest,
    Capture,
    Kill
}

public class InteractionTrigger : MonoBehaviour
{
    [SerializeField] private bool isDetected;
    [SerializeField] private InteractionType interactionType;
    [SerializeField] private InteractionBubble interactionBubble;
    private AvatarButtonUI avatarButtonUI;

    public bool IsDetected => isDetected;

    private void Start()
    {
        avatarButtonUI = PersistentCanvas.Instance.GetComponentInChildren<AvatarButtonUI>(true);
    }

    public void SetDetected(bool value)
    {
        isDetected = value;

        if (isDetected)
        {
            OpenInteraction();
        }
        else
        {
            CloseInteraction();
        }
    }

    private void OpenInteraction()
    {
        switch (interactionType)
        {
            case InteractionType.Crafting:
                interactionBubble.Show();
                break;
            case InteractionType.EquipmentInventory:
                interactionBubble.Show();
                break;

            case InteractionType.AdvancedMaterialInventory:
                interactionBubble.Show();
                break;

            case InteractionType.PotionCrafting:
                interactionBubble.Show();
                break;
            case InteractionType.LevelUp:
                interactionBubble.Show();
                break;
            case InteractionType.Rest:
                interactionBubble.Show();
                break;
        }
    }

    private void CloseInteraction()
    {
        if (interactionBubble != null)
            interactionBubble.Hide();

        if (PersistentCanvas.Instance == null)
            return;

        switch (interactionType)
        {
            case InteractionType.Crafting:
                PersistentCanvas.Instance.CraftingPanelButtonUI.Close();
                break;

            case InteractionType.EquipmentInventory:
                PersistentCanvas.Instance.EquipmentButtonUI.Close();
                break;

            case InteractionType.AdvancedMaterialInventory:
                PersistentCanvas.Instance.AdvancedMaterialButtonUI.Close();
                break;

            case InteractionType.PotionCrafting:
                PersistentCanvas.Instance.PotionPanelUI.Close();
                break;

            case InteractionType.LevelUp:
                PersistentCanvas.Instance.LevelUpPanelUI.Close();
                break;
            case InteractionType.Rest:
                PersistentCanvas.Instance.RestPanelUI.Close();
                break;
        }

        if (avatarButtonUI != null)
            avatarButtonUI.Close();
    }
}
