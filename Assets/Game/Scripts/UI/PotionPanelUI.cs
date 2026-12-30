using UnityEngine;

public class PotionPanelUI : MonoBehaviour
{
    [SerializeField] private BackpackRootUI backpackRoot;

    public bool IsPanelOpen => gameObject.activeInHierarchy;
    public void Open() => backpackRoot.Show(gameObject, BackpackMode.TransferToHealingPotion);
    public void Close() => backpackRoot.ClosePanel(gameObject);
}
