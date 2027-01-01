using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public sealed class CreaturePanelToggle : MonoBehaviour
{
    [SerializeField] private CanvasGroup group;
    [SerializeField, Tooltip("Optional child arrow. Leave empty when the button uses a single image.")]
    private RectTransform arrow;
    [SerializeField] private bool openOnPlay;

    private RectTransform panel;
    private RectTransform tab;
    private CanvasGroup tabGroup;
    private Vector2 openPosition;
    private Vector2 closedTabPosition;
    private float closedAlpha;
    private bool expanded;
    private float progress;

    private void Awake()
    {
        tab = (RectTransform)transform;
        tabGroup = GetComponent<CanvasGroup>();
        closedTabPosition = tab.anchoredPosition;
        closedAlpha = tabGroup.alpha;
        panel = (RectTransform)group.transform;
        openPosition = panel.anchoredPosition;
        GetComponent<Button>().onClick.AddListener(Toggle);
        if (openOnPlay) Toggle();
        Apply();
    }

    private void Toggle()
    {
        expanded = !expanded;
        if (arrow && arrow != tab)
        {
            Vector3 scale = arrow.localScale;
            scale.y = -scale.y;
            arrow.localScale = scale;
        }
    }

    public void Tick(bool suppressed, float deltaTime, float duration)
    {
        if (tab.gameObject.activeSelf == suppressed)
            tab.gameObject.SetActive(!suppressed);
        if (suppressed)
        {
            if (panel.gameObject.activeSelf) panel.gameObject.SetActive(false);
            return;
        }

        float next = Mathf.MoveTowards(progress, expanded ? 1f : 0f,
            deltaTime / Mathf.Max(duration, 0.01f));
        if (next == progress && panel.gameObject.activeSelf == (next > 0f)) return;
        progress = next;
        Apply();
    }

    private void Apply()
    {
        float t = Mathf.SmoothStep(0f, 1f, progress);
        float height = panel.rect.height;
        float y = Mathf.Lerp(-height, openPosition.y, t);
        panel.anchoredPosition = new Vector2(openPosition.x, y);
        tab.anchoredPosition = closedTabPosition + Vector2.up * (y + height);
        group.alpha = t;
        // Fade the tab and chevron together while keeping the button clickable.
        tabGroup.alpha = closedAlpha * (1f - t);
        group.interactable = group.blocksRaycasts = expanded && progress >= 1f;
        if (panel.gameObject.activeSelf != (progress > 0f))
            panel.gameObject.SetActive(progress > 0f);
    }
}
