using System;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentSlotUI : MonoBehaviour
{
    [SerializeField] private Image equipmentIcon;
    private readonly LevelGearLabel levelLabel = new();

    private int equipmentSlotIndex;
    private GameObject durabilityBar;
    private Image durabilityFill;

    public void CreateDurabilityBar(GameObject prefab)
    {
        if (!prefab || durabilityBar) return;
        durabilityBar = Instantiate(prefab, transform, false);
        durabilityFill = durabilityBar.transform.Find("Fill").GetComponent<Image>();
        durabilityBar.SetActive(false);
    }

    public event Action<int> OnSlotClicked;

    public void SetSlotIndex(int index)
    {
        equipmentSlotIndex = index;
    }

    public void OnClick()
    {
        OnSlotClicked?.Invoke(equipmentSlotIndex);
    }

    public void SetItem(EquipmentItem item)
    {
        equipmentIcon.enabled = true;
        levelLabel.Show(equipmentIcon, item);
        equipmentIcon.sprite = item.data._icon;
        if (durabilityBar)
        {
            durabilityBar.SetActive(true);
            InventorySlotUI.UpdateDurabilityFill(durabilityFill, item);
        }
    }

    public void Clear()
    {
        if (durabilityBar) durabilityBar.SetActive(false);
        levelLabel.Hide();
        equipmentIcon.sprite = null;
        equipmentIcon.enabled = false;
    }
}
