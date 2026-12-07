using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    private Coroutine hitStopCoroutine;

    public void Stop(float duration)
    {
        if (hitStopCoroutine != null)
            StopCoroutine(hitStopCoroutine);

        hitStopCoroutine = StartCoroutine(StopCoroutineRoutine(duration));
    }

    private IEnumerator StopCoroutineRoutine(float duration)
    {
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        hitStopCoroutine = null;
    }
}
