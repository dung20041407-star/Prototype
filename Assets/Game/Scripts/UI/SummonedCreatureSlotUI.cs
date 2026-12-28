using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SummonedCreatureSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image creatureImage;

    [Header("HP Bar")]
    [SerializeField] private GameObject hpBar;
    [SerializeField] private Image fillImage;

    [Header("HP Animation")]
    [SerializeField] private float hpAnimationDuration = 0.5f;

    private Button button;
    private int slotIndex;

    private int maxHp;
    private int lastHp = -1;

    private CreatureItem currentCreature;
    private Coroutine hpCoroutine;

    public event Action<int> OnSlotClicked;

    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(OnClick);

        Clear();
    }

    private void OnDisable()
    {
        StopHpAnimation();

        if (maxHp > 0 && lastHp >= 0)
            fillImage.fillAmount = (float)lastHp / maxHp;
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClick);
    }

    // =========================
    // SLOT
    // =========================

    public void SetSlotIndex(int index)
    {
        slotIndex = index;
    }

    public int GetSlotIndex()
    {
        return slotIndex;
    }

    public void SetCreature(
        CreatureItem creature,
        int currentHp,
        int maxHp
    )
    {
        if (creature == null || creature.data == null)
        {
            Clear();
            return;
        }

        bool isNewCreature =
            currentCreature != creature ||
            this.maxHp != maxHp;

        currentCreature = creature;
        this.maxHp = maxHp;

        creatureImage.enabled = true;
        creatureImage.sprite = creature.data._icon;

        hpBar.SetActive(maxHp > 0);

        if (isNewCreature)
        {
            StopHpAnimation();

            lastHp = -1;

            SetHp(currentHp, true);
        }
        else
        {
            SetHp(currentHp);
        }
    }

    // =========================
    // HP BAR
    // =========================

    public void SetHp(int currentHp, bool instant = false)
    {
        if (currentCreature == null || maxHp <= 0)
            return;

        currentHp = Mathf.Clamp(currentHp, 0, maxHp);

        if (lastHp == currentHp && !instant)
            return;

        lastHp = currentHp;

        float targetHp = (float)currentHp / maxHp;

        StopHpAnimation();

        if (instant ||
            !isActiveAndEnabled ||
            hpAnimationDuration <= 0f)
        {
            fillImage.fillAmount = targetHp;
            return;
        }

        hpCoroutine = StartCoroutine(AnimateHp(targetHp));
    }

    private IEnumerator AnimateHp(float targetHp)
    {
        float startHp = fillImage.fillAmount;
        float elapsed = 0f;

        while (elapsed < hpAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / hpAnimationDuration;

            fillImage.fillAmount = Mathf.Lerp(
                startHp,
                targetHp,
                t
            );

            yield return null;
        }

        fillImage.fillAmount = targetHp;

        hpCoroutine = null;
    }

    private void StopHpAnimation()
    {
        if (hpCoroutine == null)
            return;

        StopCoroutine(hpCoroutine);

        hpCoroutine = null;
    }

    // =========================
    // CLEAR
    // =========================

    public void Clear()
    {
        StopHpAnimation();

        currentCreature = null;

        maxHp = 0;
        lastHp = -1;

        creatureImage.sprite = null;
        creatureImage.enabled = false;

        fillImage.fillAmount = 0f;

        hpBar.SetActive(false);
    }

    // =========================
    // CLICK
    // =========================

    private void OnClick()
    {
        OnSlotClicked?.Invoke(slotIndex);
    }
}
