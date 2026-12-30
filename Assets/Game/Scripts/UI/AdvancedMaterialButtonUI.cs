using UnityEngine;

public class AdvancedMaterialButtonUI : MonoBehaviour
{
    [SerializeField] private BackpackRootUI backpackRoot;

    public bool IsPanelOpen => gameObject.activeInHierarchy;
    public void Open() => backpackRoot.Show(gameObject, BackpackMode.TransferToAdvancedMaterial);
    public void Close() => backpackRoot.ClosePanel(gameObject);
}
