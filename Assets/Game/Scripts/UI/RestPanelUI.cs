using System.Collections;
using UnityEngine;

public class RestPanelUI : MonoBehaviour
{
    [SerializeField] private bool isPanelOpen;
    [SerializeField] private GameObject restPanel;
    [SerializeField, Min(0f)] private float fadeInDuration = 1f;
    private CanvasGroup panelGroup;
    private Coroutine fadeIn;
    [SerializeField] private Movement movement;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;
    [SerializeField] private EquipmentButtonUI equipmentButtonUI;
    [SerializeField] private AdvancedMaterialButtonUI advancedMaterialButtonUI;

    [SerializeField] private CreatureInventoryPanelUI creatureInventoryPanel;
    [SerializeField] private BackpackRootUI backpackRoot;
    public bool IsCreatureInventoryOpen => creatureInventoryPanel.IsPanelOpen;

    public void CloseCreatureInventory() => creatureInventoryPanel.Close();

    public bool IsPanelOpen => isPanelOpen;

    public void Open()
    {
        if (isPanelOpen) return;
        backpackRoot.Close();
        isPanelOpen = true;
        if (levelUpPanelUI.IsPanelOpen)
            levelUpPanelUI.Close();
        if (!panelGroup && !restPanel.TryGetComponent(out panelGroup))
            panelGroup = restPanel.AddComponent<CanvasGroup>();

        panelGroup.alpha = fadeInDuration > 0f ? 0f : 1f;
        panelGroup.interactable = fadeInDuration <= 0f;
        restPanel.SetActive(true);
        if (fadeInDuration > 0f)
            fadeIn = StartCoroutine(FadeIn(fadeInDuration));

        movement.ToRest();
    }

    private IEnumerator FadeIn(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;
            panelGroup.alpha = Mathf.SmoothStep(0f, 1f, elapsed / duration);
        }
        panelGroup.interactable = true;
        fadeIn = null;
    }

    public void Close()
    {
        if (fadeIn != null)
        {
            StopCoroutine(fadeIn);
            fadeIn = null;
        }
        isPanelOpen = false;
        restPanel.SetActive(false);

        CheckRestState();
    }
    public void OpenLevelUpPanel()
    {
        PersistentCanvas.Instance.LevelUpPanelUI.Open();
        Close();
    }
    public void OpenEquipmentPanel() => equipmentButtonUI.Open();
    public void OpenAdvancedMaterialPanel() => advancedMaterialButtonUI.Open();
    public void OpenCreaturePanel() => creatureInventoryPanel.Open();

    public void CheckRestState()
    {
        if (isPanelOpen || levelUpPanelUI.IsPanelOpen || IsCreatureInventoryOpen ||
            equipmentButtonUI.IsPanelOpen || advancedMaterialButtonUI.IsPanelOpen)
            return;

        if (movement.IsResting)
            movement.ToRestToIdle();
    }
}
