public class CreatureItem : InventoryItem
{
    public CreatureSO data;
    public int currentHp;
    public bool isSummoned;

    public CreatureItem(CreatureSO data, int currentHp)
    {
        this.data = data;
        this.currentHp = currentHp;
        isSummoned = false;
    }
}
