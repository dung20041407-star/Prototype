using UnityEngine;
using UnityEngine.UI;
using System.Collections;

// Read the flash selected by EquipmentAppearance.LateUpdate in this same frame.
[DefaultExecutionOrder(100)]
public class MPBarUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Image fillBackgroundImage;

    [SerializeField] private Sprite rageSprite;
    [SerializeField] private RageMode rageMode;
    private Sprite normalSprite;
    private Color normalBackground;

    private void Awake()
    {
        normalSprite = fillImage.sprite;
        normalBackground = fillBackgroundImage.color;
    }

    private void LateUpdate()
    {
        bool showRage = rageMode && rageMode.ShowRageColors && rageSprite;
        Sprite sprite = showRage ? rageSprite : normalSprite;
        if (fillImage.sprite == sprite) return;

        fillImage.sprite = sprite;
        fillBackgroundImage.color = showRage ? new Color32(255, 110, 36, 255) : normalBackground;
    }

    [Header("References")]
    [SerializeField] private SummonedCreatureManager summonedCreatureManager;

    [Header("Animation")]
    [SerializeField] private float duration = 0.5f;

    private Coroutine mpCoroutine;

    private int lastMaxMP = -1;
    private int lastSpentMP = -1;
    private int lastCurrentMP = -1;

    private void OnEnable()
    {
        summonedCreatureManager.OnSummonedCreaturesChanged += UpdateMP;

        UpdateMP();
    }

    private void OnDisable()
    {
        if (summonedCreatureManager != null)
        {
            summonedCreatureManager.OnSummonedCreaturesChanged -= UpdateMP;
        }

        if (mpCoroutine != null)
        {
            StopCoroutine(mpCoroutine);
            mpCoroutine = null;
        }

        lastMaxMP = -1;
        lastCurrentMP = -1;
    }

    private void Update()
    {
        // Detect MP upgrades and loaded save data.
        if (lastMaxMP != summonedCreatureManager.TotalSummonCapacity ||
            lastSpentMP != summonedCreatureManager.SpentMP)
        {
            UpdateMP();
        }
    }

    public void UpdateMP()
    {
        lastSpentMP = summonedCreatureManager.SpentMP;
        int currentMP =
            summonedCreatureManager.AvailableSummonCapacity;

        int maxMP =
            summonedCreatureManager.TotalSummonCapacity;

        if (currentMP == lastCurrentMP && maxMP == lastMaxMP)
            return;

        bool isFirstUpdate = lastMaxMP < 0;

        lastCurrentMP = currentMP;
        lastMaxMP = maxMP;

        float targetMP = maxMP > 0
            ? (float)currentMP / maxMP
            : 0f;

        if (mpCoroutine != null)
        {
            StopCoroutine(mpCoroutine);
            mpCoroutine = null;
        }

        fillBackgroundImage.fillAmount = targetMP;

        if (isFirstUpdate || duration <= 0f)
        {
            fillImage.fillAmount = targetMP;
            return;
        }

        mpCoroutine = StartCoroutine(AnimateMP(targetMP));
    }

    private IEnumerator AnimateMP(float targetMP)
    {
        float startMP = fillImage.fillAmount;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            fillImage.fillAmount = Mathf.Lerp(
                startMP,
                targetMP,
                t
            );

            yield return null;
        }

        fillImage.fillAmount = targetMP;

        mpCoroutine = null;
    }
}