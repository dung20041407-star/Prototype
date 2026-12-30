using UnityEngine;
using UnityEngine.UI;

// The background and backpack stay enabled under this root. Only the companion
// panel changes when switching between equipment, storage and crafting.
public class BackpackRootUI : MonoBehaviour
{
    [SerializeField] private BackpackUI backpackUI;
    [SerializeField] private GameObject attributes;
    [SerializeField] private RestPanelUI restPanelUI;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;

    [Header("Inventory Tags")]
    [SerializeField] private GameObject inventoryTags;
    [SerializeField] private Button equipmentTag;
    [SerializeField] private Button materialTag;
    [SerializeField] private Button creatureTag;
    [SerializeField] private Sprite activeTagSprite;
    [SerializeField] private Sprite inactiveTagSprite;
    private GameObject activePanel;

    public bool IsOpen => gameObject.activeInHierarchy;
    public bool ShowingAttributes => IsOpen && activePanel == attributes;

    public void OpenAttributes() => Show(attributes, BackpackMode.Equipment);

    public void Show(GameObject panel, BackpackMode mode)
    {
        if (activePanel != null && activePanel != panel)
            activePanel.SetActive(false);

        activePanel = panel;
        backpackUI.SetMode(mode);
        UpdateTags(mode);
        panel.SetActive(true);
        gameObject.SetActive(true);

        // Set the destination first so a storage transition preserves Rest.
        if (levelUpPanelUI.IsPanelOpen) levelUpPanelUI.Close();
        if (restPanelUI.IsPanelOpen) restPanelUI.Close();
    }

    private void UpdateTags(BackpackMode mode)
    {
        bool equipment = mode == BackpackMode.TransferToEquipment;
        bool material = mode == BackpackMode.TransferToAdvancedMaterial;
        bool creature = mode == BackpackMode.TransferToCreature;
        SetTag(equipmentTag, equipment);
        SetTag(materialTag, material);
        SetTag(creatureTag, creature);
        inventoryTags.SetActive(equipment || material || creature);
    }

    private void SetTag(Button button, bool selected)
    {
        button.interactable = !selected;
        button.image.sprite = selected ? activeTagSprite : inactiveTagSprite;
    }

    public void ClosePanel(GameObject panel)
    {
        if (activePanel == panel) Close();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if (activePanel != null)
            activePanel.SetActive(false);
        activePanel = null;
        backpackUI.SetMode(BackpackMode.None);
        UpdateTags(BackpackMode.None);
    }
}
