using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }
    private string homeSavePath;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private BasicMaterialInventory basicMaterialInventory;
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private AdvancedMaterialInventory advancedMaterialInventory;
    [SerializeField] private CreatureInventory creatureInventory;
    [SerializeField] private EquipmentInventory equipmentInventory;
    [SerializeField] private RepairStorage repairStorage;
    [SerializeField] private HealingPotionStorage healingPotionStorage;
    [SerializeField] private Disassembler disassembler;

    [SerializeField] private List<EquipmentSO> equipmentSOs;
    [SerializeField] private List<AdvancedMaterialSO> advancedMaterialSOs;
    [SerializeField] private List<HealingPotionSO> healingPotionSOs;
    [SerializeField] private List<CreatureSO> creatureSOs;
    private bool isLoaded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        homeSavePath = Path.Combine(Application.persistentDataPath, "home_save.json");
    }

    private void OnEnable()
    {
        // Script reloads clear static fields without calling Awake again.
        if (Instance == null && isLoaded) Instance = this;
    }

    private void Start()
    {
        LoadHome();
        isLoaded = true;
    }

    private void WriteSaveFile(HomeSaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(homeSavePath, json);
    }
    public void SaveBasicMaterial()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.basicMaterialSaveData.chitinFragment = basicMaterialInventory.GetMaterialAmount(BasicMaterialType.ChitinFragment);

        data.basicMaterialSaveData.softTissue = basicMaterialInventory.GetMaterialAmount(BasicMaterialType.SoftTissue);

        data.basicMaterialSaveData.proteinFiber =basicMaterialInventory.GetMaterialAmount(BasicMaterialType.ProteinFiber);

        data.basicMaterialSaveData.hemolymph =basicMaterialInventory.GetMaterialAmount(BasicMaterialType.Hemolymph);

        WriteSaveFile(data);
        Debug.Log("Save Basic Material");
    }
    public void SavePlayerStats(bool saveDurability = false)
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.playerSaveData.baseHp = playerStats.BaseHp;
        data.playerSaveData.baseHpDamage = playerStats.BaseHpDamage;
        data.playerSaveData.baseStabilityDamage = playerStats.BaseStabilityDamage;
        data.playerSaveData.baseDefense = playerStats.BaseDefense;
        data.playerSaveData.baseAttackSpeed = playerStats.BaseAttackSpeed;
        data.playerSaveData.baseMoveSpeed = playerStats.BaseMoveSpeed;
        data.playerSaveData.summonCapacity = playerStats.SummonCapacity;
        data.playerSaveData.currentHpRatio = playerStats.CurrentHpRatio;
        if (saveDurability)
            data.backpackSaveData = SaveBackpackData();

        WriteSaveFile(data);
        Debug.Log("Save Player Stats");
    }
    public void SaveLevelUp()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.playerSaveData.level = levelSystem.Level;
        data.playerSaveData.currentExp = levelSystem.CurrentExp;
        data.playerSaveData.expToNextLevel = levelSystem.ExpToNextLevel;
        data.playerSaveData.potentialPoint = levelSystem.PotentialPoint;
        data.playerSaveData.summonCapacityCost = levelSystem.SummonCapacityCost;

        WriteSaveFile(data);
        Debug.Log("Save Level Up");
    }
    public void SavePendingUpgrades()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.playerSaveData.potentialPoint = levelSystem.PotentialPoint;
        data.playerSaveData.summonCapacityCost = levelSystem.SummonCapacityCost;

        data.playerSaveData.baseHp = playerStats.BaseHp;
        data.playerSaveData.baseHpDamage = playerStats.BaseHpDamage;
        data.playerSaveData.baseStabilityDamage = playerStats.BaseStabilityDamage;
        data.playerSaveData.summonCapacity = playerStats.SummonCapacity;

        WriteSaveFile(data);
        Debug.Log("Save Apply Upgrade");
    }
    public void SaveExperience()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.playerSaveData.currentExp = levelSystem.CurrentExp;

        WriteSaveFile(data);
        Debug.Log("Save Experience");
    }
    public void SaveBackpack() => SaveBackpack(false);

    public void SaveBackpack(bool equipmentIndicesChanged)
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.backpackSaveData = SaveBackpackData();
        if (equipmentIndicesChanged)
            data.equipmentManagerSaveData = SaveEquipmentManagerData();

        data.storedCreatures = new List<StoredCreatureData>();
        foreach (var creature in creatureInventory.Items)
        {
            data.storedCreatures.Add(new StoredCreatureData
            {
                id = creature.data._ID,
                currentHp = creature.currentHp
            });
        }

        WriteSaveFile(data);

        Debug.Log("Save Backpack");
    }
    public void SaveEquipmentManager()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.equipmentManagerSaveData = SaveEquipmentManagerData();

        WriteSaveFile(data);

        Debug.Log("Save Equipment Manager");
    }
    public void SaveAdvancedMaterialInventory()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.advancedMaterialInventorySaveData = SaveAdvancedMaterialInventoryData();

        WriteSaveFile(data);

        Debug.Log("Save Advanced Material Inventory");
    }
    public void SaveEquipmentInventory()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.equipmentInventorySaveData = SaveEquipmentInventoryData();

        WriteSaveFile(data);

        Debug.Log("Save Equipment Inventory");
    }
    public void SaveHealingPotionStorage()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.healingPotionStorageSaveData = SaveHealingPotionStorageData();

        WriteSaveFile(data);

        Debug.Log("Save Healing Potion Storage");
    }
    public void SaveRepairStorage()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.repairStorageSaveData = SaveRepairStorageData();

        WriteSaveFile(data);

        Debug.Log("Save Repair Storage");
    }
    public void SaveDisassembler()
    {
        if (!isLoaded) return;

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data = JsonUtility.FromJson<HomeSaveData>(json);

        data.disassemblerSaveData = SaveDisassemblerData();

        WriteSaveFile(data);

        Debug.Log("Save Disassembler");
    }
    public void LoadHome()
    {
        if (!File.Exists(homeSavePath))
        {
            TextAsset defaultSave =
                Resources.Load<TextAsset>("DefaultSave/home_save");

            File.WriteAllText(homeSavePath, defaultSave.text);
        }

        string json = File.ReadAllText(homeSavePath);
        HomeSaveData data =
            JsonUtility.FromJson<HomeSaveData>(json);

        if (data.MigrateDurability())
            WriteSaveFile(data);

        // 1. Player base stats
        playerStats.LoadFromSave(data.playerSaveData);

        // 2. Level
        levelSystem.LoadFromSave(data.playerSaveData);

        // 3. Basic materials
        basicMaterialInventory.SetMaterialAmount(BasicMaterialType.ChitinFragment,data.basicMaterialSaveData.chitinFragment);

        basicMaterialInventory.SetMaterialAmount(BasicMaterialType.SoftTissue,data.basicMaterialSaveData.softTissue);

        basicMaterialInventory.SetMaterialAmount(BasicMaterialType.ProteinFiber,data.basicMaterialSaveData.proteinFiber);

        basicMaterialInventory.SetMaterialAmount(BasicMaterialType.Hemolymph,data.basicMaterialSaveData.hemolymph);

        // 4. Backpack
        creatureInventory.Restore(data.storedCreatures, FindCreatureSO);
        LoadBackpack(data.backpackSaveData);

        // 5. Equipment
        LoadEquipmentManager(data.equipmentManagerSaveData);

        // 6. Advanced Materials Inventory
        LoadAdvancedMaterialInventory(data.advancedMaterialInventorySaveData);

        // 7. Equipment Inventory
        LoadEquipmentInventory(data.equipmentInventorySaveData);

        // 8. Restore HP
        playerStats.RestoreHpRatio(data.playerSaveData.currentHpRatio);

        // 9. Repair Stogare
        LoadRepairStorage(data.repairStorageSaveData);

        // 10. Healing Potion Storage
        LoadHealingPotionStorage(data.healingPotionStorageSaveData);

        // 11. Disassembler
        LoadDisassembler(data.disassemblerSaveData);
        Debug.Log("LOAD!!!");
    }
    private BackpackSaveData SaveBackpackData()
    {
        BackpackSaveData data = new BackpackSaveData();
        data.items = new List<BackpackItemSaveData>();

        foreach (InventoryItem item in backpackInventory.GetItems())
        {
            if (item == null)
                continue;

            BackpackItemSaveData itemData = new BackpackItemSaveData();

            if (item is EquipmentItem equipment)
            {
                itemData.itemType = BackpackItemType.Equipment;
                itemData.id = equipment.data._ID;
                itemData.durability = equipment.durability;
            }
            else if (item is AdvancedMaterialItem material)
            {
                itemData.itemType = BackpackItemType.AdvancedMaterial;
                itemData.id = material.data._ID;
                itemData.amount = material.amount;
            }
            else if (item is HealingPotionItem potion)
            {
                itemData.itemType = BackpackItemType.HealingPotion;
                itemData.id = potion.data._ID;
                itemData.amount = potion.amount;
            }
            else if (item is CreatureItem creature)
            {
                if (creature.data == null)
                    continue;

                itemData.itemType = BackpackItemType.Creature;
                itemData.id = creature.data._ID;
                itemData.currentHp = creature.currentHp;
            }
            else
            {
                continue;
            }

            data.items.Add(itemData);
        }

        return data;
    }

    private AdvancedMaterialInventorySaveData SaveAdvancedMaterialInventoryData()
    {
        AdvancedMaterialInventorySaveData data =
            new AdvancedMaterialInventorySaveData();

        data.items = new List<AdvancedMaterialItemSaveData>();

        IReadOnlyList<AdvancedMaterialItem> items =
            advancedMaterialInventory.GetItems();

        foreach (AdvancedMaterialItem item in items)
        {
            if (item == null || item.data == null)
                continue;

            AdvancedMaterialItemSaveData itemData =
                new AdvancedMaterialItemSaveData();

            itemData.id = item.data._ID;
            itemData.amount = item.amount;

            data.items.Add(itemData);
        }

        return data;
    }

    private EquipmentInventorySaveData SaveEquipmentInventoryData()
    {
        EquipmentInventorySaveData data =
            new EquipmentInventorySaveData();

        data.items = new List<EquipmentItemSaveData>();

        IReadOnlyList<EquipmentItem> items =
            equipmentInventory.GetItems();

        foreach (EquipmentItem item in items)
        {
            if (item == null || item.data == null)
                continue;

            EquipmentItemSaveData itemData =
                new EquipmentItemSaveData();

            itemData.id = item.data._ID;
            itemData.durability = item.durability;

            data.items.Add(itemData);
        }

        return data;
    }
    private RepairStorageSaveData SaveRepairStorageData()
    {
        RepairStorageSaveData data = new RepairStorageSaveData();

        if (!repairStorage.HasItem())
        {
            data.id = -1;
            data.durability = 0;
            return data;
        }

        EquipmentItem item = repairStorage.currentItem;

        data.id = item.data._ID;
        data.durability = item.durability;

        return data;
    }
    private HealingPotionStorageSaveData SaveHealingPotionStorageData()
    {
        HealingPotionStorageSaveData data = new HealingPotionStorageSaveData();

        data.amount = healingPotionStorage.healingPotionItem.amount;

        return data;
    }
    private DisassemblerSaveData SaveDisassemblerData()
    {
        DisassemblerSaveData data = new DisassemblerSaveData();

        if (disassembler.currentItem == null)
        {
            data.id = -1;
            data.durability = 0;

            return data;
        }

        if (disassembler.currentItem is EquipmentItem equipmentItem)
        {
            data.itemType = BackpackItemType.Equipment;
            data.id = equipmentItem.data._ID;
            data.durability = equipmentItem.durability;
        }
        else if (disassembler.currentItem is AdvancedMaterialItem advancedMaterialItem)
        {
            data.itemType = BackpackItemType.AdvancedMaterial;
            data.id = advancedMaterialItem.data._ID;
            data.durability = 0;
        }

        return data;
    }
    // Resolve recipes from the same catalogue used to reload equipment by ID.
    public EquipmentSO FindUpgrade(EquipmentSO source, AdvancedMaterialSO material)
    {
        if (source == null || !source.Accepts(material)) return null;
        foreach (var result in equipmentSOs)
        {
            if (result != null && result.tier == EquipmentTier.Advanced &&
                result.type == source.type && result.upgradeFrom == source &&
                result.upgradeMaterial == material && result.maxDurability > 0)
                return result;
        }
        return null;
    }

    private EquipmentSO FindEquipmentSO(int id)
    {
        foreach (EquipmentSO data in equipmentSOs)
        {
            if (data._ID == id)
                return data;
        }

        return null;
    }

    private AdvancedMaterialSO FindAdvancedMaterialSO(int id)
    {
        foreach (AdvancedMaterialSO data in advancedMaterialSOs)
        {
            if (data._ID == id)
                return data;
        }

        return null;
    }

    private HealingPotionSO FindHealingPotionSO(int id)
    {
        foreach (HealingPotionSO data in healingPotionSOs)
        {
            if (data._ID == id)
                return data;
        }

        return null;
    }
    private CreatureSO FindCreatureSO(int id)
    {
        foreach (CreatureSO data in creatureSOs)
        {
            if (data._ID == id)
                return data;
        }

        return null;
    }
    public CreatureSO GetCreatureSO(CreatureSpecies species)
    {
        foreach (CreatureSO data in creatureSOs)
        {
            if (data == null || data.playerPrefab == null)
                continue;

            CreatureIdentity identity =
                data.playerPrefab.GetComponent<CreatureIdentity>();

            if (identity != null && identity.Species == species)
                return data;
        }

        Debug.LogWarning($"CreatureSO not found for Species: {species}");

        return null;
    }

    public bool AddCreatureToBackpack(CreatureSO creatureData, int currentHp)
    {
        if (creatureData == null || backpackInventory == null)
            return false;

        CreatureItem creatureItem = new CreatureItem(
            creatureData,
            currentHp
        );

        return backpackInventory.Add(creatureItem);
    }
    public void LoadBackpack(BackpackSaveData data)
    {
        if (data == null)
            return;

        backpackInventory.ClearItems();

        foreach (BackpackItemSaveData itemData in data.items)
        {
            switch (itemData.itemType)
            {
                case BackpackItemType.Equipment:
                    {
                        EquipmentSO equipmentSO = FindEquipmentSO(itemData.id);

                        if (equipmentSO == null)
                        {
                            Debug.LogWarning(
                                $"Could not find EquipmentSO with ID {itemData.id}"
                            );
                            continue;
                        }

                        EquipmentItem equipmentItem = new EquipmentItem(equipmentSO);
                        equipmentItem.durability = itemData.durability;

                        if (!backpackInventory.Add(equipmentItem))
                        {
                            Debug.LogWarning(
                                $"Failed to add Equipment ID {itemData.id} to backpack."
                            );
                        }

                        break;
                    }

                case BackpackItemType.AdvancedMaterial:
                    {
                        AdvancedMaterialSO materialSO =
                            FindAdvancedMaterialSO(itemData.id);

                        if (materialSO == null)
                        {
                            Debug.LogWarning(
                                $"Could not find AdvancedMaterialSO with ID {itemData.id}"
                            );
                            continue;
                        }

                        AdvancedMaterialItem materialItem =
                            new AdvancedMaterialItem();

                        materialItem.data = materialSO;
                        materialItem.amount = itemData.amount;

                        if (!backpackInventory.Add(materialItem))
                        {
                            Debug.LogWarning(
                                $"Failed to add Advanced Material ID {itemData.id} to backpack."
                            );
                        }

                        break;
                    }

                case BackpackItemType.HealingPotion:
                    {
                        HealingPotionSO potionSO =
                            FindHealingPotionSO(itemData.id);

                        if (potionSO == null)
                        {
                            Debug.LogWarning(
                                $"Could not find HealingPotionSO with ID {itemData.id}"
                            );
                            continue;
                        }

                        HealingPotionItem potionItem =
                            new HealingPotionItem(
                                potionSO,
                                itemData.amount
                            );

                        if (!backpackInventory.AddPotion(potionItem))
                        {
                            Debug.LogWarning(
                                $"Failed to add Healing Potion ID {itemData.id} to backpack."
                            );
                        }

                        break;
                    }
                case BackpackItemType.Creature:
                    {
                        CreatureSO creatureSO = FindCreatureSO(itemData.id);

                        if (creatureSO == null)
                        {
                            Debug.LogWarning(
                                $"Could not find CreatureSO with ID {itemData.id}"
                            );

                            continue;
                        }

                        CreatureItem creatureItem = new CreatureItem(
                            creatureSO,
                            itemData.currentHp
                        );

                        if (!backpackInventory.Add(creatureItem))
                        {
                            Debug.LogWarning(
                                $"Failed to add Creature ID {itemData.id} to backpack."
                            );
                        }

                        break;
                    }
            }
        }
    }

    private EquipmentManagerSaveData SaveEquipmentManagerData()
    {
        EquipmentManagerSaveData data = new EquipmentManagerSaveData();

        data.clubBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(0));

        data.spearBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(1));

        data.armorBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(2));

        data.greavesBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(3));

        data.gauntletsBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(4));

        data.bootsBackpackSlotIndex =
            FindBackpackSlotIndex(equipmentManager.GetEquippedItem(5));

        return data;
    }
    private int FindBackpackSlotIndex(EquipmentItem equipment)
    {
        if (equipment == null)
            return -1;

        IReadOnlyList<InventoryItem> items =
            backpackInventory.GetItems();

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == equipment)
                return i;
        }

        return -1;
    }
    private void LoadEquipmentToSlot(int backpackSlotIndex)
    {
        if (backpackSlotIndex < 0)
            return;

        InventoryItem item =
            backpackInventory.GetItem(backpackSlotIndex);

        if (item is not EquipmentItem equipment)
        {
            Debug.LogWarning(
                $"Could not load equipment from Backpack slot {backpackSlotIndex}."
            );

            return;
        }

        equipmentManager.EquipItem(equipment);
    }
    public void LoadEquipmentManager(EquipmentManagerSaveData data)
    {
        if (data == null)
            return;

        LoadEquipmentToSlot(data.clubBackpackSlotIndex);
        LoadEquipmentToSlot(data.spearBackpackSlotIndex);
        LoadEquipmentToSlot(data.armorBackpackSlotIndex);
        LoadEquipmentToSlot(data.greavesBackpackSlotIndex);
        LoadEquipmentToSlot(data.gauntletsBackpackSlotIndex);
        LoadEquipmentToSlot(data.bootsBackpackSlotIndex);
    }

    private void LoadAdvancedMaterialInventory(
    AdvancedMaterialInventorySaveData data)
    {
        if (data == null)
            return;

        advancedMaterialInventory.ClearItems();

        foreach (AdvancedMaterialItemSaveData itemData in data.items)
        {
            AdvancedMaterialSO materialSO =
                FindAdvancedMaterialSO(itemData.id);

            if (materialSO == null)
            {
                Debug.LogWarning(
                    $"Could not find AdvancedMaterialSO with ID {itemData.id}"
                );

                continue;
            }

            AdvancedMaterialItem item =
                new AdvancedMaterialItem();

            item.data = materialSO;
            item.amount = itemData.amount;

            if (!advancedMaterialInventory.Add(item))
            {
                Debug.LogWarning(
                    $"Failed to add Advanced Material ID {itemData.id}"
                );
            }
        }
    }

    private void LoadEquipmentInventory(EquipmentInventorySaveData data)
    {
        if (data == null)
            return;

        equipmentInventory.ClearItems();

        foreach (EquipmentItemSaveData itemData in data.items)
        {
            EquipmentSO equipmentSO =
                FindEquipmentSO(itemData.id);

            if (equipmentSO == null)
            {
                Debug.LogWarning(
                    $"Could not find EquipmentSO with ID {itemData.id}"
                );

                continue;
            }

            EquipmentItem equipmentItem =
                new EquipmentItem(equipmentSO);

            equipmentItem.durability =
                itemData.durability;

            equipmentInventory.Add(equipmentItem);
        }
    }
    private void LoadRepairStorage(RepairStorageSaveData data)
    {
        if (data == null)
            return;

        if (data.id < 0)
            return;

        EquipmentSO equipmentSO = FindEquipmentSO(data.id);

        if (equipmentSO == null)
        {
            Debug.LogWarning(
                $"Could not find EquipmentSO with ID {data.id}"
            );
            return;
        }

        EquipmentItem equipmentItem =
            new EquipmentItem(equipmentSO);

        equipmentItem.durability = data.durability;

        repairStorage.currentItem = equipmentItem;
        repairStorage.NotifyCurrentItemChanged();
    }
    private void LoadHealingPotionStorage(HealingPotionStorageSaveData data)
    {
        if (data == null)
            return;

        healingPotionStorage.LoadFromSave(data);
    }
    private void LoadDisassembler(DisassemblerSaveData data)
    {
        if (data == null)
            return;

        if (data.id < 0)
            return;

        switch (data.itemType)
        {
            case BackpackItemType.Equipment:
                {
                    EquipmentSO equipmentSO = FindEquipmentSO(data.id);

                    if (equipmentSO == null)
                    {
                        Debug.LogWarning(
                            $"Could not find EquipmentSO with ID {data.id}"
                        );
                        return;
                    }

                    EquipmentItem equipmentItem = new EquipmentItem(equipmentSO);
                    equipmentItem.durability = data.durability;

                    disassembler.currentItem = equipmentItem;
                    break;
                }

            case BackpackItemType.AdvancedMaterial:
                {
                    AdvancedMaterialSO advancedMaterialSO =
                        FindAdvancedMaterialSO(data.id);

                    if (advancedMaterialSO == null)
                    {
                        Debug.LogWarning(
                            $"Could not find AdvancedMaterialSO with ID {data.id}"
                        );
                        return;
                    }

                    AdvancedMaterialItem advancedMaterialItem =
                        new AdvancedMaterialItem();

                    advancedMaterialItem.data = advancedMaterialSO;
                    advancedMaterialItem.amount = 1;

                    disassembler.currentItem = advancedMaterialItem;
                    break;
                }

            default:
                Debug.LogWarning(
                    $"Unsupported item type in Disassembler: {data.itemType}"
                );
                return;
        }

        disassembler.NotifyCurrentItemChanged();
    }
}
