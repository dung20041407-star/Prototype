using UnityEngine;

public class SummonedCreatureUI : MonoBehaviour
{
    private const int SlotCount = SummonedCreatureManager.MaxSummonedSlots;

    [Header("References")]
    [SerializeField] private SummonedCreatureManager summonedCreatureManager;
    [SerializeField] private AvatarButtonUI avatarButtonUI;

    [Header("Slot Settings")]
    [SerializeField] private SummonedCreatureSlotUI slotPrefab;
    [SerializeField] private Transform slotParent;

    private SummonedCreatureSlotUI[] slots;

    private void Awake()
    {
        CreateSlots();
    }

    private void OnEnable()
    {
        if (summonedCreatureManager != null)
        {
            summonedCreatureManager.OnSummonedCreaturesChanged += Refresh;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (summonedCreatureManager != null)
        {
            summonedCreatureManager.OnSummonedCreaturesChanged -= Refresh;
        }
    }

    private void Update()
    {
        UpdateCurrentHp();
    }

    private void CreateSlots()
    {
        if (slotPrefab == null || slotParent == null)
        {
            Debug.LogError(
                "[SummonedCreatureUI] Slot Prefab or Slot Parent is missing.",
                this
            );

            return;
        }

        slots = new SummonedCreatureSlotUI[SlotCount];

        for (int i = 0; i < SlotCount; i++)
        {
            SummonedCreatureSlotUI slot = Instantiate(
                slotPrefab,
                slotParent
            );

            slot.SetSlotIndex(i);
            slot.OnSlotClicked += OnSlotClicked;
            slot.Clear();

            slots[i] = slot;
        }
    }

    public void Refresh()
    {
        if (slots == null || summonedCreatureManager == null)
            return;

        for (int i = 0; i < SlotCount; i++)
        {
            CreatureItem creature =
                summonedCreatureManager.GetSummonedCreature(i);

            if (creature == null)
            {
                slots[i].Clear();
                continue;
            }

            int currentHp = summonedCreatureManager.GetSummonedCurrentHp(i);

            int maxHp = summonedCreatureManager.GetSummonedMaxHp(i);

            slots[i].SetCreature(creature, currentHp, maxHp);
        }
    }

    private void UpdateCurrentHp()
    {
        if (slots == null || summonedCreatureManager == null)
            return;

        for (int i = 0; i < SlotCount; i++)
        {
            CreatureItem creature =
                summonedCreatureManager.GetSummonedCreature(i);

            if (creature == null)
                continue;

            int currentHp =
                summonedCreatureManager.GetSummonedCurrentHp(i);

            slots[i].SetHp(currentHp);
        }
    }

    private void OnSlotClicked(int slotIndex)
    {
        if (summonedCreatureManager == null)
            return;

        if (avatarButtonUI == null)
        {
            Debug.LogError(
                "[SummonedCreatureUI] AvatarButtonUI is missing.",
                this
            );

            return;
        }

        if (slotIndex < 0 || slotIndex >= SlotCount)
            return;

        CreatureItem creature =
            summonedCreatureManager.GetSummonedCreature(slotIndex);

        if (creature == null)
            return;

        // Backpack đang mở: thu hồi sinh vật về Backpack.
        if (avatarButtonUI.IsBackpackOpen)
        {
            summonedCreatureManager.UnSummon(slotIndex);
        }
        // Backpack đang đóng: hồi máu sinh vật.
        else
        {
            summonedCreatureManager.HealEnemy(slotIndex);
        }
    }

    private void OnDestroy()
    {
        if (slots == null)
            return;

        foreach (SummonedCreatureSlotUI slot in slots)
        {
            if (slot != null)
            {
                slot.OnSlotClicked -= OnSlotClicked;
            }
        }
    }
}
