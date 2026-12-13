using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SummonedCreatureSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image creatureImage;
    [SerializeField] private TMP_Text hpText;

    private Button button;
    private int slotIndex;

    public event Action<int> OnSlotClicked;

    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(OnClick);

        Clear();
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClick);
    }

    public void SetSlotIndex(int index)
    {
        slotIndex = index;
    }

    public int GetSlotIndex()
    {
        return slotIndex;
    }

    public void SetCreature(CreatureItem creature, int currentHp)
    {
        if (creature == null || creature.data == null)
        {
            Clear();
            return;
        }

        creatureImage.enabled = true;
        creatureImage.sprite = creature.data._icon;

        SetHp(currentHp);
    }

    public void SetHp(int currentHp)
    {
        hpText.text = $"{currentHp}";
    }

    public void Clear()
    {
        creatureImage.sprite = null;
        creatureImage.enabled = false;

        hpText.text = "";
    }

    private void OnClick()
    {
        OnSlotClicked?.Invoke(slotIndex);
    }
}
