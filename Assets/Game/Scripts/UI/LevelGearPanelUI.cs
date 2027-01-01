using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class LevelGearPanelUI : MonoBehaviour
{
    [SerializeField] private CraftingSystem forge;
    [SerializeField] private BasicMaterialInventory materials;
    [SerializeField] private InventorySlotUI slot;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text cost;
    [SerializeField] private TMP_Text status;
    [SerializeField] private Button upgrade;

    private void OnEnable()
    {
        slot.OnSlotClicked += TakeOut;
        upgrade.onClick.AddListener(Upgrade);
        forge.ForgeChanged += Refresh;
        materials.OnInventoryChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        slot.OnSlotClicked -= TakeOut;
        upgrade.onClick.RemoveListener(Upgrade);
        forge.ForgeChanged -= Refresh;
        materials.OnInventoryChanged -= Refresh;
    }

    public void Select(int index)
    {
        if (!forge.PlaceInForge(index))
            status.text = forge.ForgeItem == null ? "Select equipment" : "Take out the current item first";
    }

    private void TakeOut(int index)
    {
        if (forge.ForgeItem != null && !forge.TakeFromForge())
            status.text = "Backpack full";
    }

    private void Upgrade() => forge.LevelUpEquipment();

    private string Line(string label, BasicMaterialType type, int required)
    {
        int available = materials.GetMaterialAmount(type);
        string color = available >= required ? "#A4F69B" : "#FF9982";
        return $"{label}  <color={color}>{available}/{required}</color>";
    }

    private void Refresh()
    {
        var item = forge.ForgeItem;
        slot.SetItem(item);
        upgrade.interactable = forge.CheckLevelUp(out var reason);
        if (item?.data is not LevelGearSO gear)
        {
            title.text = "Equipment Level Up";
            cost.text = "Select an item from your backpack";
            status.text = "Unequip gear before upgrading";
            return;
        }

        title.text = gear._itemName + (gear.CanAdvance ? $"  >  Lv.{gear.nextLevel.level}" : "");
        if (!gear.CanAdvance)
        {
            cost.text = "Max level";
            status.text = "Tap the slot to take out";
            return;
        }

        var price = gear.nextLevel._cost;
        cost.text = string.Join("\n",
            Line("Chitin", BasicMaterialType.ChitinFragment, price.chitinCost),
            Line("Tissue", BasicMaterialType.SoftTissue, price.softTissueCost),
            Line("Fiber", BasicMaterialType.ProteinFiber, price.proteinFiberCost),
            Line("Hemolymph", BasicMaterialType.Hemolymph, price.hemolymphCost));
        status.text = reason ??
            $"Durability  {gear.maxDurability} > {gear.nextLevel.maxDurability}";
    }
}
