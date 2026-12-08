using UnityEngine;

public class PlayerLootCollector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CreatureIdentity playerIdentity;
    [SerializeField] private BasicMaterialInventory basicMaterialInventory;
    [SerializeField] private BackpackInventory backpackInventory;

    private void Awake()
    {
        if (playerIdentity == null)
            playerIdentity = GetComponent<CreatureIdentity>();

        if (basicMaterialInventory == null)
        {
            basicMaterialInventory =
                GetComponentInChildren<BasicMaterialInventory>(true);
        }

        if (backpackInventory == null)
        {
            backpackInventory =
                GetComponentInChildren<BackpackInventory>(true);
        }
    }

    public bool IsPlayer(CreatureIdentity identity)
    {
        return identity != null &&
               identity == playerIdentity &&
               identity.Faction == Faction.Player &&
               identity.Species == CreatureSpecies.None;
    }

    public bool CollectBasicMaterial(
        CreatureIdentity collector,
        BasicMaterialType materialType,
        int amount)
    {
        if (!IsPlayer(collector) ||
            basicMaterialInventory == null ||
            amount <= 0)
        {
            return false;
        }

        basicMaterialInventory.AddMaterial(materialType, amount);

        SaveSystem.Instance.SaveBasicMaterial();

        return true;
    }

    public bool CollectAdvancedMaterial(
        CreatureIdentity collector,
        AdvancedMaterialSO materialData,
        int amount)
    {
        if (!IsPlayer(collector) ||
            backpackInventory == null ||
            materialData == null ||
            amount <= 0)
        {
            return false;
        }

        AdvancedMaterialItem item = new AdvancedMaterialItem
        {
            data = materialData,
            amount = amount
        };

        return backpackInventory.Add(item);
    }
}