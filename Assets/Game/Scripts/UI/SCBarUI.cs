using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SCBarUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Image fillBackgroundImage;

    [Header("References")]
    [SerializeField] private SummonedCreatureManager summonedCreatureManager;

    [Header("Animation")]
    [SerializeField] private float duration = 0.5f;

    private Coroutine scCoroutine;

    private int lastMaxSC = -1;
    private int lastCurrentSC = -1;

    private void OnEnable()
    {
        summonedCreatureManager.OnSummonedCreaturesChanged += UpdateSC;

        UpdateSC();
    }

    private void OnDisable()
    {
        if (summonedCreatureManager != null)
        {
            summonedCreatureManager.OnSummonedCreaturesChanged -= UpdateSC;
        }

        if (scCoroutine != null)
        {
            StopCoroutine(scCoroutine);
            scCoroutine = null;
        }

        lastMaxSC = -1;
        lastCurrentSC = -1;
    }

    private void Update()
    {
        // Detect SC upgrades and loaded save data.
        if (lastMaxSC != summonedCreatureManager.TotalSummonCapacity)
        {
            UpdateSC();
        }
    }

    public void UpdateSC()
    {
        int currentSC =
            summonedCreatureManager.AvailableSummonCapacity;

        int maxSC =
            summonedCreatureManager.TotalSummonCapacity;

        if (currentSC == lastCurrentSC && maxSC == lastMaxSC)
            return;

        bool isFirstUpdate = lastMaxSC < 0;

        lastCurrentSC = currentSC;
        lastMaxSC = maxSC;

        float targetSC = maxSC > 0
            ? (float)currentSC / maxSC
            : 0f;

        if (scCoroutine != null)
        {
            StopCoroutine(scCoroutine);
            scCoroutine = null;
        }

        fillBackgroundImage.fillAmount = targetSC;

        if (isFirstUpdate || duration <= 0f)
        {
            fillImage.fillAmount = targetSC;
            return;
        }

        scCoroutine = StartCoroutine(AnimateSC(targetSC));
    }

    private IEnumerator AnimateSC(float targetSC)
    {
        float startSC = fillImage.fillAmount;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            fillImage.fillAmount = Mathf.Lerp(
                startSC,
                targetSC,
                t
            );

            yield return null;
        }

        fillImage.fillAmount = targetSC;

        scCoroutine = null;
    }
}