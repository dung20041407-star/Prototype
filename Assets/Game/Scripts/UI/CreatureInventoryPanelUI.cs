using UnityEngine;

public class CreatureInventoryPanelUI : MonoBehaviour
{
    [SerializeField] private BackpackRootUI backpackRoot;
    [SerializeField] private CreatureInventory creatureInventory;
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private InventorySlotUI slotPrefab;

    private readonly InventorySlotUI[] slots = new InventorySlotUI[CreatureInventory.Capacity];

    public bool IsPanelOpen => gameObject.activeInHierarchy;
    public void Open() => backpackRoot.Show(gameObject, BackpackMode.TransferToCreature);
    public void Close() => backpackRoot.ClosePanel(gameObject);

    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = Instantiate(slotPrefab, transform);
            slots[i].SetSlotIndex(i);
            slots[i].OnSlotClicked += Withdraw;
        }
    }

    private void Withdraw(int index) => creatureInventory.Withdraw(backpackInventory, index);

    private void OnEnable()
    {
        creatureInventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (creatureInventory != null)
            creatureInventory.OnInventoryChanged -= Refresh;
    }

    private void Refresh()
    {
        var items = creatureInventory.Items;
        for (int i = 0; i < slots.Length; i++)
            slots[i].SetItem(i < items.Count ? items[i] : null);
    }
}
