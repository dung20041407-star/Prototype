using UnityEngine;

public class EquipmentButtonUI : MonoBehaviour
{
    [SerializeField] private BackpackRootUI backpackRoot;

    public bool IsPanelOpen => gameObject.activeInHierarchy;
    public void Open() => backpackRoot.Show(gameObject, BackpackMode.TransferToEquipment);
    public void Close() => backpackRoot.ClosePanel(gameObject);
}
