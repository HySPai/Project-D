using UnityEngine;

/// <summary>
/// Spawns fading ink afterimages of the player while rolling: one on roll start, then one every spawnInterval until
/// the roll ends or the player dies. Ghosts come from a ring pool of maxGhosts, so no more than that exist at once.
/// Scaled time: ghosts freeze with the world during hit stop. Implements design/quick-specs/game-feel-pass.md section 3.
/// </summary>
public class PlayerRollAfterimage : MonoBehaviour
{
    [SerializeField] private SO_AfterimageConfig config;
    [SerializeField] private SkinnedMeshRenderer source;
    [SerializeField] private AfterimageGhost ghostPrefab;

    private readonly AfterimageSchedule schedule = new AfterimageSchedule();

    private PlayerState state;
    private AfterimageGhost[] ghosts;
    private int nextGhost;

    /// <summary>Builds the ghost pool and listens to the roll flag; PlayerController calls it once in Awake.</summary>
    public void Initialize(PlayerState state)
    {
        this.state = state;
        BuildPool();

        state.OnRollingChanged += HandleRollingChanged;
        state.OnDied += StopTrail;
    }

    private void OnDestroy()
    {
        if (state != null)
        {
            state.OnRollingChanged -= HandleRollingChanged;
            state.OnDied -= StopTrail;
        }

        if (ghosts == null) return;
        for (int i = 0; i < ghosts.Length; i++)
            if (ghosts[i] != null) Destroy(ghosts[i].gameObject);
    }

    private void Update()
    {
        int due = schedule.Tick(Time.deltaTime);
        for (int i = 0; i < due; i++)
            SpawnGhost();
    }

    /// <summary>Stops the trail and hides every ghost, e.g. on a world reset.</summary>
    public void ResetGhosts()
    {
        schedule.Stop();
        if (ghosts == null) return;
        for (int i = 0; i < ghosts.Length; i++)
            if (ghosts[i] != null) ghosts[i].Hide();
    }

    private void HandleRollingChanged(bool rolling)
    {
        if (!rolling || state.IsDead)
        {
            StopTrail();
            return;
        }

        if (config == null) return;

        int due = schedule.Start(config.spawnInterval);
        for (int i = 0; i < due; i++)
            SpawnGhost();
    }

    private void StopTrail() => schedule.Stop();

    private void BuildPool()
    {
        if (config == null || ghostPrefab == null) return;

        ghosts = new AfterimageGhost[Mathf.Max(1, config.maxGhosts)];
        for (int i = 0; i < ghosts.Length; i++)
        {
            ghosts[i] = Instantiate(ghostPrefab);
            ghosts[i].name = ghostPrefab.name + " " + i;
            ghosts[i].Hide();
        }
    }

    private void SpawnGhost()
    {
        if (ghosts == null || source == null) return;

        AfterimageGhost ghost = ghosts[nextGhost];
        nextGhost = (nextGhost + 1) % ghosts.Length;
        ghost.Show(source, config);
    }
}
