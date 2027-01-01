using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A slot can be reused by potions, creatures and equipment.
internal sealed class LevelGearLabel
{
    private TextMeshProUGUI text;

    public void Show(Image icon, EquipmentItem item)
    {
        if (item?.data is not LevelGearSO gear)
        {
            Hide();
            return;
        }

        if (!text)
        {
            var label = new GameObject("Equipment Level", typeof(RectTransform), typeof(Image));
            label.layer = icon.gameObject.layer;
            var background = label.GetComponent<Image>();
            background.raycastTarget = false;
            background.color = new Color32(53, 32, 22, 218);
            var rect = background.rectTransform;
            rect.SetParent(icon.transform, false);
            rect.anchorMin = new Vector2(0.02f, 0.22f);
            rect.anchorMax = new Vector2(0.98f, 0.78f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            var caption = new GameObject("Caption", typeof(RectTransform), typeof(TextMeshProUGUI));
            caption.layer = label.layer;
            text = caption.GetComponent<TextMeshProUGUI>();
            rect = text.rectTransform;
            rect.SetParent(label.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            text.raycastTarget = false;
            text.enableAutoSizing = true;
            text.fontSizeMin = 10;
            text.fontSizeMax = 26;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color32(255, 241, 205, 255);
        }
        text.transform.parent.gameObject.SetActive(true);
        text.text = gear._itemName.Replace(" Lv.", "\nLv.");
    }

    public void Hide()
    {
        if (text) text.transform.parent.gameObject.SetActive(false);
    }
}
