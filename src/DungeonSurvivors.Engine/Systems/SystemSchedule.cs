using DungeonSurvivors.Engine.Utils;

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
    private readonly ISystem[] _systems;

    public SystemSchedule(ISystem[] systems) => _systems = systems;

    public bool IsEmpty => _systems.Length == 0;

    public void Execute(in SystemUpdateContext context)
    {
        for (int i = 0; i < _systems.Length; i++)
        {
            var system = _systems[i];
            using (Profiler.Measure(system.GetType().Name))
            {
                system.Update(context);
            }
        }
    }
}