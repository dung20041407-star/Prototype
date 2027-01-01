using UnityEngine;

public enum BackpackMode
{
    Equipment,
    TransferToEquipment,
    TransferToAdvancedMaterial,
    TransferToHealingPotion,
    TransferToDisassembler,
    TransferToRepair,
    None,
    TransferToCreature,
    UpgradeEquipment,
    LevelEquipment
}

public class BackpackUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private InventorySlotUI[] slots;
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private Transform slotParent;

    [Header("Inventory Systems")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private EquipmentInventory equipmentInventory;
    [SerializeField] private AdvancedMaterialInventory advancedMaterialInventory;
    [SerializeField] private CreatureInventory creatureInventory;
    [SerializeField] private HealingPotionStorage healingPotionStorage;
    [SerializeField] private Disassembler disassembler;
    [SerializeField] private RepairStorage repairStorage;

    [Header("Creature")]
    [SerializeField] private SummonedCreatureManager summonedCreatureManager;

    [SerializeField] private EquipmentUpgradeUI upgradePanel;
    [SerializeField] private LevelGearPanelUI levelPanel;
    private BackpackMode currentMode;

    public void SetMode(BackpackMode mode)
    {
        currentMode = mode;
        if (isActiveAndEnabled) Refresh();
    }

    private void Awake()
    {
        CreateSlots();
        backpackInventory.OnInventoryChanged += Refresh;
    }

    private void OnEnable() => Refresh();

    private void OnDestroy()
    {
        if (backpackInventory != null)
            backpackInventory.OnInventoryChanged -= Refresh;
    }

    public void Refresh()
    {
        if (slots == null || backpackInventory == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            InventoryItem item = backpackInventory.GetItem(i);
            if (currentMode == BackpackMode.UpgradeEquipment)
                item = upgradePanel.BackpackDisplay(item);

            if (item == null)
                slots[i].Clear();
            else
                slots[i].SetItem(item);
        }
    }

    private void CreateSlots()
    {
        if (backpackInventory == null || slotPrefab == null || slotParent == null)
        {
            Debug.LogError("[BackpackUI] Missing required references.");
            return;
        }

        int slotCount = backpackInventory.maxSlot;
        slots = new InventorySlotUI[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            slots[i] = Instantiate(slotPrefab, slotParent);
            slots[i].ConfigureBackpackSlot();
            slots[i].SetSlotIndex(i);
            slots[i].OnSlotClicked += OnSlotClicked;
        }
    }

    public void OnSlotClicked(int slotIndex)
    {
        InventoryItem item = backpackInventory.GetItem(slotIndex);

        if (item == null)
            return;

        switch (currentMode)
        {
            case BackpackMode.Equipment:

                if (item is EquipmentItem equipment)
                {
                    equipmentManager.EquipItem(equipment);
                }
                else if (item is CreatureItem creature)
                {
                    if (summonedCreatureManager == null)
                    {
                        Debug.LogError(
                            "[BackpackUI] SummonedCreatureManager is missing."
                        );

                        return;
                    }

                    if (creature.isSummoned)
                    {
                        Debug.LogWarning(
                            "[BackpackUI] This creature is already summoned."
                        );

                        return;
                    }

                    summonedCreatureManager.Summon(slotIndex);
                }
                else
                {
                    Debug.Log("Item cannot be equipped or summoned.");
                }

                break;

            case BackpackMode.TransferToEquipment:

                inventoryManager.TransferEquipmentFromBackpackInventoryToEquipmentInventory(
                    backpackInventory,
                    equipmentInventory,
                    slotIndex
                );

                break;

            case BackpackMode.TransferToAdvancedMaterial:

                inventoryManager.TransferAdvancedMaterialFromBackpackInventoryToAdvancedMaterialInventory(
                    backpackInventory,
                    advancedMaterialInventory,
                    slotIndex
                );

                break;

            case BackpackMode.TransferToCreature:
                creatureInventory.Deposit(backpackInventory, slotIndex);
                break;

            case BackpackMode.TransferToHealingPotion:

                inventoryManager.TransferHealingPotionFromBackpackInventoryToHealingPotionStorage(
                    backpackInventory,
                    healingPotionStorage,
                    slotIndex
                );

                break;

            case BackpackMode.TransferToDisassembler:

                disassembler.SetItem(slotIndex);
                break;

            case BackpackMode.TransferToRepair:

                repairStorage.SetItem(slotIndex);
                break;

            case BackpackMode.LevelEquipment:
                levelPanel.Select(slotIndex);
                break;

            case BackpackMode.UpgradeEquipment:
                upgradePanel.Select(item);
                break;

            case BackpackMode.None:
                break;
        }
    }
}
