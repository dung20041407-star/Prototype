using UnityEngine;
using TMPro;

public class LevelUpPanelUI : MonoBehaviour
{
    [SerializeField] private bool isPanelOpen;
    [SerializeField] private AvatarButtonUI avatarButtonUI;
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private TMP_Text pendingHpPotentialPoint;
    [SerializeField] private TMP_Text pendingDmgPotentialPoint;
    [UnityEngine.Serialization.FormerlySerializedAs("pendingSCPotentialPoint")]
    [SerializeField] private TMP_Text pendingMPPotentialPoint;
    [SerializeField] private TMP_Text previewHp;
    [SerializeField] private TMP_Text previewDamage;
    [SerializeField] private TMP_Text previewSummonCapacity;

    [SerializeField] private GameObject levelUpButton;
    [SerializeField] private GameObject applyButton;

    public bool IsPanelOpen => isPanelOpen;

    private void Update()
    {
        pendingHpPotentialPoint.text = levelSystem.PendingHpPoint.ToString();
        pendingDmgPotentialPoint.text = levelSystem.PendingDamagepoint.ToString();
        pendingMPPotentialPoint.text = levelSystem.PendingSummonCapacityPoint.ToString();
        previewHp.text = levelSystem.PreviewHp.ToString();
        previewDamage.text = levelSystem.PreviewDamage.ToString();
        previewSummonCapacity.text = levelSystem.PreviewSummonCapacity.ToString();

        if (levelSystem.IsUsingPotentialPoint)
        {
            applyButton.SetActive(true);
            levelUpButton.SetActive(false);
        }
        else
        {
            applyButton.SetActive(false);
            levelUpButton.SetActive(true);
        }
    }
    public void Close()
    {
        isPanelOpen = false;
        levelUpPanel.SetActive(false);
        levelSystem.CancelPendingUpgrades();

        PersistentCanvas.Instance.RestPanelUI.CheckRestState();
    }
    public void Open()
    {
        avatarButtonUI.Close();
        isPanelOpen = true;
        levelUpPanel.SetActive(true);
    }
}
