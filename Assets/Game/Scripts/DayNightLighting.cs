using UnityEngine;
using UnityEngine.Rendering.Universal;

[ExecuteAlways, RequireComponent(typeof(Light2D))]
public sealed class DayNightLighting : MonoBehaviour
{
    [SerializeField, Tooltip("Use local device time during play. Disable to test with Hour.")]
    private bool useDeviceTime = true;
    [SerializeField, Range(0f, 24f)] private float hour = 12f;
    [SerializeField, Range(0f, 1f)] private float nightIntensityScale = 0.6f;
    [SerializeField] private Color midnight = new Color(0.23f, 0.32f, 0.54f);
    [SerializeField] private Color twilight = new Color(1f, 0.76f, 0.59f);
    [SerializeField] private Light2D[] warmLights;

    private Light2D sky;
    private static float? sessionHour;
    private float appliedHour;

    private double nextClockRead;
    public bool IsDay => appliedHour >= 6f && appliedHour < 18f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() => sessionHour = null;

    private void OnEnable()
    {
        sky = GetComponent<Light2D>();
        if (Application.IsPlaying(gameObject) && sessionHour.HasValue)
            hour = sessionHour.Value;
        RefreshLighting(true);
    }

    private void OnValidate() => nextClockRead = -1;

    private void Update() => RefreshLighting(nextClockRead < 0);

    private void OnApplicationPause(bool paused)
    {
        if (!paused) RefreshLighting(true);
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused) RefreshLighting(true);
    }

    private void RefreshLighting(bool force)
    {
        if (!sky) return;
        bool playing = Application.IsPlaying(gameObject);
        float currentHour = hour;
        if (playing && useDeviceTime)
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (!force && now < nextClockRead) return;
            nextClockRead = now + 1;
            var local = System.DateTime.Now;
            currentHour = local.Hour + local.Minute / 60f + local.Second / 3600f;
        }
        else
        {
            nextClockRead = 0;
            if (playing) sessionHour = hour;
        }
        if (!force && currentHour == appliedHour) return;
        appliedHour = currentHour;

        // Mirror the morning curve around noon so midnight wraps seamlessly.
        float morning = 12f - Mathf.Abs(currentHour - 12f);
        float daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4f, 8f, morning));
        float warmth = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Abs(morning - 6f) / 2f);
        sky.color = Color.Lerp(Color.Lerp(midnight, Color.white, daylight), twilight, warmth);
        sky.intensity = Mathf.Lerp(0.35f, 0.55f, morning / 6f)
                      + 0.35f * daylight + 0.1f * Mathf.InverseLerp(6f, 12f, morning);

        sky.intensity *= Mathf.SmoothStep(nightIntensityScale, 1f, Mathf.InverseLerp(4f, 6f, morning));

        if (warmLights == null) return;
        foreach (Light2D lightSource in warmLights)
            if (lightSource)
                lightSource.intensity = Mathf.Lerp(1.25f, 0.08f, daylight);
    }
}
