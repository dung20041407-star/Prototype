using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public sealed class RageButtonUI : MonoBehaviour
{
    [SerializeField] private RageMode rage;
    private TextMeshProUGUI label;
    private Image background;

    private void Awake()
    {
        background = GetComponent<Image>();
        var caption = new GameObject("Rage State", typeof(RectTransform), typeof(TextMeshProUGUI));
        caption.layer = gameObject.layer;
        label = caption.GetComponent<TextMeshProUGUI>();
        var rect = label.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 38;
        label.outlineWidth = 0.2f;
    }

    private void OnEnable()
    {
        if (!rage) return;
        rage.Changed += Refresh;
        Refresh(rage.IsActive);
    }

    private void OnDisable()
    {
        if (rage) rage.Changed -= Refresh;
    }

    private void Refresh(bool active)
    {
        background.color = active ? new Color32(215, 14, 21, 255) : new Color32(68, 41, 52, 225);
        label.text = active ? "RAGE\n<size=75%>ON</size>" : "RAGE\n<size=75%>OFF</size>";
    }
}
