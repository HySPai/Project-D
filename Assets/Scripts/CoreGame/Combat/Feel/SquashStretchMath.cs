using UnityEngine;

/// <summary>Pure squash and stretch rules: volume-preserving scale, landing stretch and pulse priority.</summary>
public static class SquashStretchMath
{
    /// <summary>Scale for stretch s on one axis, clamped to [min, max]; the other two axes get 1/sqrt(s) so x*y*z = 1.</summary>
    public static Vector3 StretchToScale(SquashAxis axis, float stretch, float min, float max)
    {
        float s = Mathf.Clamp(stretch, min, max);
        float side = 1f / Mathf.Sqrt(s);

        return axis == SquashAxis.Z
            ? new Vector3(side, side, s)
            : new Vector3(side, s, side);
    }

    /// <summary>0..1 landing strength from the fall speed: 0 at or below minSpeed, 1 at or above maxSpeed.</summary>
    public static float LandingStrength(float fallSpeed, float minSpeed, float maxSpeed) =>
        Mathf.InverseLerp(minSpeed, maxSpeed, Mathf.Abs(fallSpeed));

    /// <summary>Peak Y stretch of a landing: 1 - squashMax * LandingStrength.</summary>
    public static float LandingStretch(float fallSpeed, float minSpeed, float maxSpeed, float squashMax) =>
        1f - squashMax * LandingStrength(fallSpeed, minSpeed, maxSpeed);

    /// <summary>
    /// True when a new pulse may replace the active one: nothing is active, the new pulse is at least as important,
    /// or the active pulse is already easing back out.
    /// </summary>
    public static bool CanReplace(int newPriority, int activePriority, bool activeInPhaseIn) =>
        activePriority <= 0 || newPriority >= activePriority || !activeInPhaseIn;

    /// <summary>
    /// Re-expresses a scale given in the character's axes in the local axes of a child whose rest rotation is
    /// restLocalRotation (e.g. an armature rotated -90 degrees on X). Each local axis takes the character axis it is closest to.
    /// </summary>
    public static Vector3 ToLocalAxes(Vector3 characterScale, Quaternion restLocalRotation)
    {
        Vector3 result = Vector3.one;
        for (int i = 0; i < 3; i++)
        {
            Vector3 unit = Vector3.zero;
            unit[i] = 1f;
            Vector3 dir = restLocalRotation * unit;

            int dominant = 0;
            if (Mathf.Abs(dir.y) > Mathf.Abs(dir[dominant])) dominant = 1;
            if (Mathf.Abs(dir.z) > Mathf.Abs(dir[dominant])) dominant = 2;

            result[i] = characterScale[dominant];
        }
        return result;
    }
}
