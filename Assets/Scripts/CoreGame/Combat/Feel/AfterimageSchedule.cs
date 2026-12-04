/// <summary>Pure spawn timing of an afterimage trail: one ghost on start, then one every interval until Stop.</summary>
public sealed class AfterimageSchedule
{
    private float interval;
    private float accumulator;
    private bool running;

    public bool IsRunning => running;

    /// <summary>Starts a trail and returns how many ghosts to spawn right now (always 1).</summary>
    public int Start(float spawnInterval)
    {
        interval = spawnInterval;
        accumulator = 0f;
        running = true;
        return 1;
    }

    /// <summary>Advances by deltaTime seconds and returns how many ghosts are due; 0 when stopped or deltaTime is 0.</summary>
    public int Tick(float deltaTime)
    {
        if (!running || interval <= 0f || deltaTime <= 0f) return 0;

        accumulator += deltaTime;
        int due = 0;
        while (accumulator >= interval)
        {
            accumulator -= interval;
            due++;
        }
        return due;
    }

    /// <summary>Stops spawning; ghosts already spawned keep fading on their own.</summary>
    public void Stop()
    {
        running = false;
        accumulator = 0f;
    }
}
