using UnityEngine;
using UnityEngine.Rendering.Universal;

public sealed class RageMode : MonoBehaviour
{
    private const int WhiteHairLevel = 500;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private Light2D rageLight;
    [SerializeField, Range(0f, 1f)] private float silverIntensityScale = 0.85f;
    [SerializeField, Range(0f, 1f)] private float silverRadiusScale = 0.8f;
    private bool baseHairFlash;
    public bool ShowRageColors => IsActive && !baseHairFlash;
    private float fullIntensity, fullInnerRadius, fullOuterRadius;
    private const int MPPerSecond = 10;
    private double nextDrainTime;
    private bool active;
    private Movement movement;
    private void Awake() => movement = GetComponentInParent<Movement>();
    private RageStartEffect startEffect;
    public bool HasWhiteHair => levelSystem && levelSystem.Level >= WhiteHairLevel;
    public bool IsActive => active;
    public bool IsEmpowered => active && movement && !movement.IsPoweringUp;
    public bool IsCharging => startEffect && startEffect.IsCharging;

    public void SetSilverFlash(bool silver)
    {
        bool dim = silver && IsActive && isActiveAndEnabled;
        if (dim == baseHairFlash) return;
        baseHairFlash = dim;
        if (!rageLight) return;
        if (dim)
        {
            fullIntensity = rageLight.intensity;
            fullInnerRadius = rageLight.pointLightInnerRadius;
            fullOuterRadius = rageLight.pointLightOuterRadius;
        }

        float scale = dim ? silverRadiusScale : 1f;
        rageLight.intensity = dim ? fullIntensity * silverIntensityScale : fullIntensity;
        rageLight.pointLightOuterRadius = fullOuterRadius * scale;
        rageLight.pointLightInnerRadius = fullInnerRadius * scale;
    }

    private void OnEnable()
    {
        if (rageLight) rageLight.enabled = IsActive;
    }

    private void OnDisable()
    {
        SetSilverFlash(false);
        if (rageLight) rageLight.enabled = false;
    }

    private void LateUpdate()
    {
        if (IsEmpowered) TickDrain(Time.timeAsDouble);
    }

    private void TickDrain(double now)
    {
        var stats = movement.PlayerStats;
        if (stats.CurrentMP <= 0)
        {
            SetActive(false);
            return;
        }

        // Start the clock on the first frame after Power Up.
        if (nextDrainTime == 0) nextDrainTime = now + 1;
        if (now < nextDrainTime) return;

        int ticks = 1 + (int)(now - nextDrainTime);
        nextDrainTime += ticks;
        stats.SpendRageMP(ticks * MPPerSecond);
        if (stats.CurrentMP == 0) SetActive(false);
    }

    public event System.Action<bool> Changed;

    public void Toggle() => SetActive(!IsActive);

    public void SetActive(bool active)
    {
        if (active == this.active) return;
        if (active && (!movement || movement.PlayerStats.CurrentMP <= 0 || !movement.TryPowerUp())) return;
        if (!active && movement && movement.IsPoweringUp) return;
        this.active = active;
        nextDrainTime = 0;
        if (!active) SetSilverFlash(false);
        if (rageLight) rageLight.enabled = active && isActiveAndEnabled;
        Changed?.Invoke(active);
        if (!active) return;

        if (!startEffect)
        {
            var prefab = Resources.Load<RageStartEffect>("RageStartEffect");
            if (!prefab)
            {
                Debug.LogError("Missing RageStartEffect prefab.", this);
                return;
            }
            startEffect = Instantiate(prefab, transform, false);
        }
        startEffect.Play(GetComponent<SpriteRenderer>());
    }
}
