using System.Collections;
using UnityEngine;

public class InteractionBubble : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private InteractionType interactionType;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.2f;

    private Vector3 originalScale;
    private Coroutine scaleCoroutine;

    private bool isVisible;
    private bool canInteract;

    private void Awake()
    {
        originalScale = transform.localScale;

        transform.localScale = Vector3.zero;
        canInteract = false;
        isVisible = false;
    }

    public void Show()
    {
        if (isVisible)
            return;

        isVisible = true;
        canInteract = false;

        StartScaleAnimation(originalScale);
    }

    public void Hide()
    {
        if (!isVisible)
            return;

        isVisible = false;
        canInteract = false;

        StartScaleAnimation(Vector3.zero);
    }

    private void StartScaleAnimation(Vector3 targetScale)
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }

        scaleCoroutine = StartCoroutine(ScaleAnimation(targetScale));
    }

    private IEnumerator ScaleAnimation(Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / animationDuration;

            transform.localScale = Vector3.Lerp(
                startScale,
                targetScale,
                progress
            );

            yield return null;
        }

        transform.localScale = targetScale;

        canInteract = isVisible;
        scaleCoroutine = null;
    }

    public void Interact()
    {
        if (!canInteract)
            return;

        switch (interactionType)
        {
            case InteractionType.Crafting:
                PersistentCanvas.Instance.CraftingPanelButtonUI.Open();
                break;

            case InteractionType.EquipmentInventory:
                PersistentCanvas.Instance.EquipmentButtonUI.Open();
                break;

            case InteractionType.AdvancedMaterialInventory:
                PersistentCanvas.Instance.AdvancedMaterialButtonUI.Open();
                break;

            case InteractionType.PotionCrafting:
                PersistentCanvas.Instance.PotionPanelUI.Open();
                break;
            case InteractionType.LevelUp:
                PersistentCanvas.Instance.LevelUpPanelUI.Open();
                break;
            case InteractionType.Rest:
                PersistentCanvas.Instance.RestPanelUI.Open();
                break;
        }
    }
}
