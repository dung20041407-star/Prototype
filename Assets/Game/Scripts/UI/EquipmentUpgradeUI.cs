using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentUpgradeUI : MonoBehaviour
{
    [SerializeField] private BackpackInventory inventory;
    [SerializeField] private BackpackUI backpack;
    [SerializeField] private InventorySlotUI equipmentSlot;
    [SerializeField] private InventorySlotUI materialSlot;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text message;

    private EquipmentItem equipment;
    private AdvancedMaterialItem material;

    private void OnEnable()
    {
        equipmentSlot.OnSlotClicked += ReturnEquipment;
        materialSlot.OnSlotClicked += ReturnMaterial;
        upgradeButton.onClick.AddListener(Upgrade);
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        equipmentSlot.OnSlotClicked -= ReturnEquipment;
        materialSlot.OnSlotClicked -= ReturnMaterial;
        upgradeButton.onClick.RemoveListener(Upgrade);
        if (inventory != null) inventory.OnInventoryChanged -= Refresh;
        equipment = null;
        material = null;
        if (backpack != null && backpack.isActiveAndEnabled) backpack.Refresh();
    }

    // Reserve inputs in the UI until both can be committed in a single save.
    public InventoryItem BackpackDisplay(InventoryItem item)
    {
        if (item == null || item == equipment) return null;
        if (item != material) return item;
        return material.amount > 1
            ? new AdvancedMaterialItem { data = material.data, amount = material.amount - 1 }
            : null;
    }

    public void Select(InventoryItem item)
    {
        if (!isActiveAndEnabled) return;
        if (item is EquipmentItem gear)
        {
            if (!inventory.CanUpgrade(gear))
            {
                message.text = gear.isEquipped ? "Unequip first" :
                    gear.data is not EquipmentSO recipe || recipe.tier != EquipmentTier.Basic ? "Basic equipment only" : "Repair to full durability first";
                return;
            }
            if (material != null && !((EquipmentSO)gear.data).Accepts(material.data))
            {
                message.text = "Incompatible material";
                return;
            }
            equipment = gear;
        }
        else if (item is AdvancedMaterialItem part && part.amount > 0 && part.data != null)
        {
            if (equipment != null && !((EquipmentSO)equipment.data).Accepts(part.data))
            {
                message.text = "Incompatible material";
                return;
            }
            material = part;
        }
        else return;
        Refresh();
    }

    private void ReturnEquipment(int index)
    {
        equipment = null;
        Refresh();
    }

    private void ReturnMaterial(int index)
    {
        material = null;
        Refresh();
    }

    private void Refresh()
    {
        if (!inventory.CanUpgrade(equipment)) equipment = null;
        if (material != null && (material.amount < 1 || !inventory.GetItems().Contains(material)))
            material = null;

        equipmentSlot.SetItem(equipment);
        materialSlot.SetItem(material == null ? null :
            new AdvancedMaterialItem { data = material.data, amount = 1 });
        var result = SaveSystem.Instance != null
            ? SaveSystem.Instance.FindUpgrade(equipment?.data, material?.data)
            : null;
        upgradeButton.interactable = result != null;
        if (result != null)
        {
            string effect = result.effects?.Count > 0 && result.effects[0] != null
                ? result.effects[0].description : "No special effect";
            message.text = $"<size=30>{result._itemName}</size>\n<size=25>{effect}</size>";
        }
        else
        {
            message.text = equipment == null ? "Select full durability gear" :
                material == null ? "Select matching material" : "No recipe";
        }
        backpack.Refresh();
    }

    private void Upgrade()
    {
        var gear = equipment;
        var part = material;
        // Clear before the inventory change event, even if the stack has more units.
        equipment = null;
        material = null;
        if (!inventory.TryUpgrade(gear, part))
        {
            equipment = gear;
            material = part;
            Refresh();
        }
    }
}
