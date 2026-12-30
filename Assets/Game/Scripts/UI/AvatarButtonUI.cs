using UnityEngine;

public class AvatarButtonUI : MonoBehaviour
{
    [SerializeField] private BackpackRootUI backpackRoot;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;
    [SerializeField] private RestPanelUI restPanelUI;

    public bool IsBackpackOpen => backpackRoot.IsOpen;

    public void Toggle()
    {
        if (IsBackpackOpen || levelUpPanelUI.IsPanelOpen || restPanelUI.IsPanelOpen)
            Close();
        else
            Open();
    }

    public void Close()
    {
        backpackRoot.Close();
        if (levelUpPanelUI.IsPanelOpen) levelUpPanelUI.Close();
        if (restPanelUI.IsPanelOpen) restPanelUI.Close();
    }

    public void Open() => backpackRoot.OpenAttributes();
}
