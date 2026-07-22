namespace DungeonSurvivors.Engine.Systems;

/// <summary>
/// Immutable, ordered list of systems for a single <see cref="UpdateStage"/>.
///
/// Knows nothing about timing — it simply runs its systems in order with
/// whatever context the loop hands it. The loop decides the cadence
/// (variable once per frame vs. fixed accumulator) by controlling the
/// <see cref="SystemUpdateContext.DeltaTime"/> it passes in.
/// </summary>
internal sealed class SystemSchedule
{
    private readonly IEngineSystem[] _systems;

    public SystemSchedule(IEngineSystem[] systems) => _systems = systems;

    public bool IsEmpty => _systems.Length == 0;

    public void Execute(in SystemUpdateContext context)
    {
        foreach (IEngineSystem system in _systems)
        {
            system.Update(context);
        }
    }
}
