using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    private readonly LevelGearLabel levelLabel = new();
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private TMP_Text durabilityText;
    [SerializeField] private GameObject equipIcon;
    [SerializeField] private GameObject durabilityBar;
    [SerializeField] private Image durabilityFill;

    private bool showDurabilityBar;

    public void ConfigureBackpackSlot()
    {
        showDurabilityBar = true;
        durabilityText.gameObject.SetActive(false);
    }

    private void UpdateDurabilityBar(EquipmentItem equipment)
    {
        if (!showDurabilityBar) return;

        durabilityBar.SetActive(equipment != null);
        if (equipment == null) return;

        UpdateDurabilityFill(durabilityFill, equipment);
    }

    internal static void UpdateDurabilityFill(Image fill, EquipmentItem equipment)
    {
        int max = equipment.data.maxDurability;
        float ratio = max > 0 ? Mathf.Clamp01((float)equipment.durability / max) : 0f;
        fill.fillAmount = ratio;
        fill.color = ratio < 0.25f ? Color.red
            : ratio <= 0.5f ? Color.yellow
            : Color.green;
    }

    public event Action<int> OnSlotClicked;

    private int slotIndex;

    public void SetSlotIndex(int index)
    {
        slotIndex = index;
    }

    public int GetSlotIndex()
    {
        return slotIndex;
    }

    public void SetItem(InventoryItem item)
    {
        if (item == null)
        {
            Clear();
            return;
        }

        icon.enabled = true;
        levelLabel.Show(icon, item as EquipmentItem);
        UpdateDurabilityBar(item as EquipmentItem);

        if (item is EquipmentItem equipment)
        {
            equipIcon.SetActive(false);
            icon.sprite = equipment.data._icon;
            amountText.text = "";
            if (!showDurabilityBar)
                durabilityText.text = equipment.durability.ToString();
        }
        else if (item is AdvancedMaterialItem material)
        {
            equipIcon.SetActive(false);
            icon.sprite = material.data._icon;
            amountText.text = material.amount.ToString();
            durabilityText.text = "";
        }
        else if (item is HealingPotionItem potion)
        {
            equipIcon.SetActive(false);
            icon.sprite = potion.data._icon;
            amountText.text = potion.data.RestoresMP ? $"MP {potion.amount}" : potion.amount.ToString();
            durabilityText.text = "";
        }
        else if (item is CreatureItem creature)
        {
            equipIcon.SetActive(false);
            icon.sprite = creature.data._icon;
            amountText.text = "";
            durabilityText.text = "";
        }
    }

    public void Clear()
    {
        UpdateDurabilityBar(null);
        levelLabel.Hide();
        icon.sprite = null;
        icon.enabled = false;

        equipIcon.SetActive(false);

        amountText.text = "";
        durabilityText.text = "";
    }

    public void OnClick()
    {
        OnSlotClicked?.Invoke(slotIndex);
    }
}
