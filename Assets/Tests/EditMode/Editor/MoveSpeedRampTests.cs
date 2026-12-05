using NUnit.Framework;

public class MoveSpeedRampTests
{
    private const float Acceleration = 20f;
    private const float Deceleration = 30f;
    private const float Dt = 0.1f;

    [Test]
    public void BelowTarget_RisesByAccelerationTimesDt()
    {
        float result = PlayerState.StepMoveSpeed(0f, 5f, Acceleration, Deceleration, Dt);

        Assert.AreEqual(Acceleration * Dt, result, 0.0001f);
    }

    [Test]
    public void AboveTarget_FallsByDecelerationTimesDt()
    {
        float result = PlayerState.StepMoveSpeed(5f, 0f, Acceleration, Deceleration, Dt);

        Assert.AreEqual(5f - Deceleration * Dt, result, 0.0001f);
    }

    [Test]
    public void CloseToTarget_StopsExactlyOnTarget()
    {
        float rising = PlayerState.StepMoveSpeed(4.9f, 5f, Acceleration, Deceleration, Dt);
        float falling = PlayerState.StepMoveSpeed(0.5f, 0f, Acceleration, Deceleration, Dt);

        Assert.AreEqual(5f, rising);
        Assert.AreEqual(0f, falling);
    }

    [Test]
    public void ZeroRate_SnapsToTarget()
    {
        float rising = PlayerState.StepMoveSpeed(0f, 8f, 0f, Deceleration, Dt);
        float falling = PlayerState.StepMoveSpeed(8f, 1f, Acceleration, 0f, Dt);

        Assert.AreEqual(8f, rising);
        Assert.AreEqual(1f, falling);
    }
}
