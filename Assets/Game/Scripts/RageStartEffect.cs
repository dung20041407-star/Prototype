using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class RageStartEffect : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField, Min(1f)] private float framesPerSecond = 20f;
    private SpriteRenderer effect;
    // The largest burst is rage_start_effect_9 (the tenth sprite).
    private const int BurstIndex = 9;
    public bool IsCharging { get; private set; }

    public void Play(SpriteRenderer body)
    {
        StopAllCoroutines();
        effect = GetComponent<SpriteRenderer>();
        effect.sortingLayerID = body.sortingLayerID;
        effect.sortingOrder = body.sortingOrder - 1;
        StartCoroutine(PlayOnce());
    }

    private IEnumerator PlayOnce()
    {
        float start = Time.time;
        int index = 0;
        while (index < frames.Length)
        {
            IsCharging = index < BurstIndex;
            effect.sprite = frames[index];
            yield return null;
            index = Mathf.FloorToInt((Time.time - start) * framesPerSecond);
        }
        IsCharging = false;
        effect.sprite = null;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        IsCharging = false;
        if (effect) effect.sprite = null;
    }
}
