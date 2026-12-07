using UnityEngine;

public class CombatEffectManager : MonoBehaviour
{
    public static CombatEffectManager Instance { get; private set; }

    [SerializeField] private HitStop hitStop;
    [SerializeField] private CameraShake cameraShake;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    public void PlayHitStop(float duration)
    {
        hitStop.Stop(duration);
    }

    public void PlayCameraShake(float intensity)
    {
        cameraShake.Shake(intensity);
    }

    public void PlayHitEffect(float hitStopDuration, float shakeIntensity)
    {
        PlayHitStop(hitStopDuration);
        PlayCameraShake(shakeIntensity);
    }
    public void LightAttack()
    {
        PlayHitEffect(0.03f, 0.05f);
    }
    public void HeavyAttack()
    {
        PlayHitEffect(0.05f, 0.1f);
    }
}
