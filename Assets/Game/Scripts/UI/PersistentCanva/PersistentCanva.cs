using UnityEngine;
using UnityEngine.UI;

public class PersistentCanvas : MonoBehaviour
{
    public static PersistentCanvas Instance { get; private set; }

    public CraftingPanelButtonUI CraftingPanelButtonUI { get; private set; }
    public EquipmentButtonUI EquipmentButtonUI { get; private set; }

    public AdvancedMaterialButtonUI AdvancedMaterialButtonUI { get; private set; }

    public PotionPanelUI PotionPanelUI { get; private set; }

    public LevelUpPanelUI LevelUpPanelUI { get; private set; }

    public RestPanelUI RestPanelUI { get; private set; }

    private SummonedCreatureUI creaturePanel;
    private bool restoreCreaturePanel;
    private ComboButtonUI comboButton;
    private UsingPotionButtonUI potionButton;
    private BasicMaterialPanelUI basicMaterials;
    private bool restoreCombo, restorePotion, restoreMaterials;
    [SerializeField] private Color backdropColor = new Color32(48, 31, 20, 115);
    private Image backdrop;
    private BackpackRootUI backpackRoot;
    private CreatureInventoryPanelUI creatureInventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CraftingPanelButtonUI = GetComponentInChildren<CraftingPanelButtonUI>(true);

        EquipmentButtonUI = GetComponentInChildren<EquipmentButtonUI>(true);

        AdvancedMaterialButtonUI = GetComponentInChildren<AdvancedMaterialButtonUI>(true);

        PotionPanelUI = GetComponentInChildren<PotionPanelUI>(true);

        LevelUpPanelUI = GetComponentInChildren<LevelUpPanelUI>(true);

        RestPanelUI = GetComponentInChildren<RestPanelUI>(true);
        creaturePanel = GetComponentInChildren<SummonedCreatureUI>(true);
        comboButton = GetComponentInChildren<ComboButtonUI>(true);
        potionButton = GetComponentInChildren<UsingPotionButtonUI>(true);
        basicMaterials = GetComponentInChildren<BasicMaterialPanelUI>(true);

        DontDestroyOnLoad(gameObject);
    }

    private void LateUpdate()
    {
        if (backdrop == null)
            CreateBackdrop();

        bool restOrLevel = IsVisible(RestPanelUI) || IsVisible(LevelUpPanelUI);
        bool restMenu = restOrLevel || IsVisible(EquipmentButtonUI)
            || IsVisible(AdvancedMaterialButtonUI) || IsVisible(creatureInventory);
        bool crafting = IsVisible(CraftingPanelButtonUI) || IsVisible(PotionPanelUI);

        bool dimWorld = restOrLevel || backpackRoot.IsOpen;
        if (backdrop.enabled != dimWorld)
            backdrop.enabled = dimWorld;
        if (backdrop.color != backdropColor)
            backdrop.color = backdropColor;

        HideWhile(comboButton, restMenu, ref restoreCombo);
        HideWhile(potionButton, restMenu, ref restorePotion);
        HideWhile(basicMaterials, restMenu || backpackRoot.ShowingAttributes, ref restoreMaterials);
        HideWhile(creaturePanel, restOrLevel || crafting, ref restoreCreaturePanel);
    }

    private static void HideWhile(Component target, bool hidden, ref bool restore)
    {
        if (target == null) return;
        if (hidden && target.gameObject.activeSelf)
        {
            restore = true;
            target.gameObject.SetActive(false);
        }
        else if (!hidden && restore)
        {
            restore = false;
            target.gameObject.SetActive(true);
        }
    }

    private void CreateBackdrop()
    {
        backpackRoot = GetComponentInChildren<BackpackRootUI>(true);
        creatureInventory = GetComponentInChildren<CreatureInventoryPanelUI>(true);

        // The first child renders above the world but behind every HUD element.
        var layer = new GameObject("Panel Backdrop", typeof(RectTransform), typeof(Image));
        layer.layer = gameObject.layer;
        backdrop = layer.GetComponent<Image>();
        backdrop.raycastTarget = false;
        var rect = backdrop.rectTransform;
        rect.SetParent(transform, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static bool IsVisible(Component panel)
    {
        return panel != null && panel.gameObject.activeInHierarchy;
    }
}
