using NUnit.Framework;
using UnityEngine;

public class SquashStretchMathTests
{
    private const float MinStretch = 0.75f;
    private const float MaxStretch = 1.25f;
    private const float VolumeTolerance = 0.001f;
    private const float LandMinSpeed = 6f;
    private const float LandMaxSpeed = 14f;
    private const float LandSquashMax = 0.25f;

    private static float Volume(Vector3 scale) => scale.x * scale.y * scale.z;

    [Test]
    public void StretchToScale_PreservesVolume_AcrossRange([Values(0.5f, 0.75f, 0.85f, 0.92f, 1f, 1.08f, 1.25f, 1.6f)] float stretch)
    {
        Vector3 y = SquashStretchMath.StretchToScale(SquashAxis.Y, stretch, MinStretch, MaxStretch);
        Vector3 z = SquashStretchMath.StretchToScale(SquashAxis.Z, stretch, MinStretch, MaxStretch);

        Assert.AreEqual(1f, Volume(y), VolumeTolerance);
        Assert.AreEqual(1f, Volume(z), VolumeTolerance);
    }

    [Test]
    public void StretchToScale_SpecExample_Matches()
    {
        Vector3 scale = SquashStretchMath.StretchToScale(SquashAxis.Y, 0.85f, MinStretch, MaxStretch);

        Assert.AreEqual(0.85f, scale.y, 0.0001f);
        Assert.AreEqual(1.085f, scale.x, 0.001f);
        Assert.AreEqual(1.085f, scale.z, 0.001f);
    }

    [Test]
    public void StretchToScale_ClampsToLimits()
    {
        Vector3 low = SquashStretchMath.StretchToScale(SquashAxis.Y, 0.2f, MinStretch, MaxStretch);
        Vector3 high = SquashStretchMath.StretchToScale(SquashAxis.Z, 3f, MinStretch, MaxStretch);

        Assert.AreEqual(MinStretch, low.y, 0.0001f);
        Assert.AreEqual(MaxStretch, high.z, 0.0001f);
    }

    [Test]
    public void LandingStretch_BelowMinSpeed_IsRest()
    {
        Assert.AreEqual(1f, SquashStretchMath.LandingStretch(3f, LandMinSpeed, LandMaxSpeed, LandSquashMax), 0.0001f);
    }

    [Test]
    public void LandingStretch_AtOrAboveMaxSpeed_IsFullSquash()
    {
        float stretch = SquashStretchMath.LandingStretch(-20f, LandMinSpeed, LandMaxSpeed, LandSquashMax);

        Assert.AreEqual(1f - LandSquashMax, stretch, 0.0001f);
    }

    [Test]
    public void LandingStretch_SpecHalfSecondFall_IsAbout0945()
    {
        float stretch = SquashStretchMath.LandingStretch(7.8f, LandMinSpeed, LandMaxSpeed, LandSquashMax);

        Assert.AreEqual(0.944f, stretch, 0.002f);
    }

    [Test]
    public void CanReplace_FollowsPriorityRules()
    {
        Assert.IsTrue(SquashStretchMath.CanReplace(1, 0, false), "nothing active");
        Assert.IsTrue(SquashStretchMath.CanReplace(4, 1, true), "higher wins");
        Assert.IsTrue(SquashStretchMath.CanReplace(1, 1, true), "equal replaces");
        Assert.IsFalse(SquashStretchMath.CanReplace(1, 3, true), "lower skipped while higher eases in");
        Assert.IsTrue(SquashStretchMath.CanReplace(1, 3, false), "lower replaces once higher eases out");
    }

    [Test]
    public void ToLocalAxes_Identity_KeepsScale()
    {
        Vector3 scale = new Vector3(1.1f, 0.8f, 1.2f);

        Assert.AreEqual(scale, SquashStretchMath.ToLocalAxes(scale, Quaternion.identity));
    }

    [Test]
    public void ToLocalAxes_ArmatureRotatedMinus90X_SwapsYAndZ()
    {
        Vector3 scale = new Vector3(1.1f, 0.8f, 1.2f);
        Vector3 local = SquashStretchMath.ToLocalAxes(scale, Quaternion.Euler(-90f, 0f, 0f));

        Assert.AreEqual(1.1f, local.x, 0.0001f);
        Assert.AreEqual(1.2f, local.y, 0.0001f);
        Assert.AreEqual(0.8f, local.z, 0.0001f);
    }
}
