using DG.Tweening;
using NUnit.Framework;
using UnityEngine;

public class GameFeelTimingTests
{
    private const float Peak = 1f;
    private const float Hold = 0.0167f;
    private const float Fade = 0.05f;
    private const float RetriggerInterval = 0.34f;
    private const float SpawnInterval = 0.035f;
    private const float Frame = 1f / 60f;

    [Test]
    public void HitFlash_DuringHold_IsPeakTimesIntensity()
    {
        Assert.AreEqual(Peak, HitFlashMath.Evaluate(0f, Peak, 1f, Hold, Fade, Ease.OutQuad), 0.0001f);
        Assert.AreEqual(0.5f, HitFlashMath.Evaluate(0f, Peak, 0.5f, Hold, Fade, Ease.OutQuad), 0.0001f);
    }

    [Test]
    public void HitFlash_ZeroIntensity_NeverFlashes()
    {
        for (float t = 0f; t <= Hold + Fade; t += 0.005f)
            Assert.AreEqual(0f, HitFlashMath.Evaluate(t, Peak, 0f, Hold, Fade, Ease.OutQuad), 0.0001f);
    }

    [Test]
    public void HitFlash_AfterHoldAndFade_IsZero()
    {
        Assert.AreEqual(0f, HitFlashMath.Evaluate(Hold + Fade, Peak, 1f, Hold, Fade, Ease.OutQuad), 0.0001f);
    }

    [Test]
    public void HitFlash_OutQuad_DropsBelowHalfOneFrameAfterHold()
    {
        float value = HitFlashMath.Evaluate(Hold + Frame, Peak, 1f, Hold, Fade, Ease.OutQuad);

        Assert.Less(value, 0.5f);
    }

    [Test]
    public void HitFlash_RetriggerGate_CapsAtThreePerSecond()
    {
        float last = float.NegativeInfinity;
        int flashes = 0;
        for (int i = 0; i < 10; i++)
        {
            float now = i * 0.2f;
            if (!HitFlashMath.CanRetrigger(now, last, RetriggerInterval)) continue;
            last = now;
            flashes++;
        }

        Assert.LessOrEqual(flashes, 6);
        Assert.IsFalse(HitFlashMath.CanRetrigger(0.3f, 0f, RetriggerInterval));
        Assert.IsTrue(HitFlashMath.CanRetrigger(0.34f, 0f, RetriggerInterval));
    }

    [Test]
    public void HitFlash_ShouldFlash_SkipsStatusBlockedParriedAndZero()
    {
        DamageResult hit = new DamageResult(10f, false, false, false);

        Assert.IsTrue(HitFlashMath.ShouldFlash(DamageSource.Weapon, hit));
        Assert.IsFalse(HitFlashMath.ShouldFlash(DamageSource.Status, hit));
        Assert.IsFalse(HitFlashMath.ShouldFlash(DamageSource.Weapon, new DamageResult(10f, true, false, false)));
        Assert.IsFalse(HitFlashMath.ShouldFlash(DamageSource.Weapon, new DamageResult(10f, false, true, false)));
        Assert.IsFalse(HitFlashMath.ShouldFlash(DamageSource.Weapon, new DamageResult(0f, false, false, false)));
    }

    [Test]
    public void Afterimage_PointTwoSecondRollAt60Fps_SpawnsSixToSeven()
    {
        AfterimageSchedule schedule = new AfterimageSchedule();
        int spawned = schedule.Start(SpawnInterval);
        for (int i = 0; i < 12; i++)
            spawned += schedule.Tick(Frame);

        Assert.GreaterOrEqual(spawned, 6);
        Assert.LessOrEqual(spawned, 7);
    }

    [Test]
    public void Afterimage_StoppedOrFrozen_SpawnsNothing()
    {
        AfterimageSchedule schedule = new AfterimageSchedule();
        schedule.Start(SpawnInterval);

        Assert.AreEqual(0, schedule.Tick(0f), "hit stop freezes the trail");

        schedule.Stop();
        Assert.AreEqual(0, schedule.Tick(1f));
    }

    [Test]
    public void KillZoom_Hold_MatchesSpecPerWeapon()
    {
        Assert.AreEqual(0.04f, KillZoomMath.HoldDuration(0.10f, 0.06f, 0.04f), 0.0001f);
        Assert.AreEqual(0.09f, KillZoomMath.HoldDuration(0.15f, 0.06f, 0.04f), 0.0001f);
    }

    [Test]
    public void CooldownGate_BlocksUntilCooldownPasses()
    {
        CooldownGate gate = new CooldownGate();

        Assert.IsTrue(gate.TryConsume(0f, 0.22f));
        Assert.IsFalse(gate.TryConsume(0.1f, 0.22f));
        Assert.IsTrue(gate.TryConsume(0.22f, 0.22f));
    }

    [Test]
    public void GroundProbe_ShortStepDown_ReportsShortAirTime_LongFallReportsSpeed()
    {
        GroundProbeSettings settings = new GroundProbeSettings(new LayerMask(), 0.3f, -5.55f, -20f, -5f, 1f, 1.5f);
        CharacterGroundProbe probe = new CharacterGroundProbe();

        probe.Integrate(true, Frame, in settings);
        Assert.IsFalse(probe.JustLanded);

        for (int i = 0; i < 30; i++)
            probe.Integrate(false, Frame, in settings);
        probe.Integrate(true, Frame, in settings);

        Assert.IsTrue(probe.JustLanded);
        Assert.AreEqual(0.5f, probe.LastAirTime, 0.001f);
        Assert.AreEqual(5f + 5.55f * 0.5f, probe.LastLandingSpeed, 0.01f);

        probe.Integrate(true, Frame, in settings);
        Assert.IsFalse(probe.JustLanded);
    }
}
