using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ComboButtonUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Movement movement;
    private TextMeshProUGUI modeLabel;
    private float pressedAt;
    private int? pointer;
    private bool longPress;

    public void OnPointerDown(PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Left) return;
        pointer = data.pointerId;
        longPress = false;
        pressedAt = Time.unscaledTime;
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (pointer != data.pointerId) return;
        pointer = null;
        longPress = Time.unscaledTime - pressedAt >= 0.6f;
    }

    public void OnComboClick()
    {
        if (longPress && movement)
        {
            movement.ToggleAttackMode();
            UpdateModeLabel();
        }
        else
            equipmentManager.SwitchWeaponState();
        longPress = false;
    }

    private void Start()
    {
        if (!movement) return;
        var caption = new GameObject("Attack Mode", typeof(RectTransform), typeof(TextMeshProUGUI));
        caption.layer = gameObject.layer;
        modeLabel = caption.GetComponent<TextMeshProUGUI>();
        var rect = modeLabel.rectTransform;
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = new Vector2(1f, 0.32f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        modeLabel.raycastTarget = false;
        modeLabel.alignment = TextAlignmentOptions.Center;
        modeLabel.fontSize = 32;
        modeLabel.outlineWidth = 0.25f;
        UpdateModeLabel();
    }

    private void UpdateModeLabel()
    {
        modeLabel.text = movement.ManualAttack ? "MANUAL" : "AUTO";
    }

    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private Image buttonImage;

    [Header("Combo Icons")]
    [SerializeField] private Sprite bluntIcon;
    [SerializeField] private Sprite sharpIcon;

    private void OnEnable()
    {
        equipmentManager.OnEquipmentChanged += UpdateIcon;
        UpdateIcon();
    }

    private void OnDisable()
    {
        pointer = null;
        longPress = false;
        equipmentManager.OnEquipmentChanged -= UpdateIcon;
    }

    public void UpdateIcon()
    {
        buttonImage.sprite =
            equipmentManager.currentWeaponState == WeaponHandState.Blunt
            ? bluntIcon
            : sharpIcon;
    }
}
