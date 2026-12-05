using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Blends the morning and afternoon grading volumes by the clock and drives the scene fog colour. Linear fog measured
/// from the camera gives the painterly haze: the top of the isometric frame and deep pits fade toward the fog colour.
/// </summary>
public class TimeOfDayGrade : MonoBehaviour
{
    [SerializeField] private DayNightCycle dayNight;

    [Header("Grade")]
    [SerializeField] private Volume morningVolume;
    [SerializeField] private Volume afternoonVolume;
    [SerializeField] private float afternoonBlendStartHour = 11f;
    [SerializeField] private float afternoonBlendEndHour = 15f;

    [Header("Fog")]
    [SerializeField] private Gradient fogColor;
    [SerializeField] private FogMode fogMode = FogMode.Linear;
    [SerializeField] private float fogDensity = 0.006f;
    [Min(0f)]
    [SerializeField] private float fogStart = 14f;
    [Min(0f)]
    [SerializeField] private float fogEnd = 40f;

    private void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = fogMode;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = Mathf.Max(fogEnd, fogStart + 0.01f);
    }

    private void LateUpdate()
    {
        float day = 1f - dayNight.NightFactor;
        float afternoon = DayNightMath.Smooth(Mathf.InverseLerp(afternoonBlendStartHour, afternoonBlendEndHour, dayNight.Hour));

        morningVolume.weight = day * (1f - afternoon);
        afternoonVolume.weight = day * afternoon;

        RenderSettings.fogColor = fogColor.Evaluate(dayNight.Hour / DayNightMath.HoursPerDay);
    }
}
