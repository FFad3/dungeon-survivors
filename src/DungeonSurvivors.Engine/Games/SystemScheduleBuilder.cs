using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

internal sealed class SystemScheduleBuilder : ISystemScheduleBuilder
{
    private readonly List<SystemDescriptor> _systems = [];

    private bool _isBuilt;

    public void Add(
        IGameSystem system,
        UpdateStage stage,
        int order = 0)
    {
        ThrowIfBuilt();
        ArgumentNullException.ThrowIfNull(system);

        _systems.Add(new SystemDescriptor(system, stage, order));
    }

    internal ISystemScheduler Build()
    {
        ThrowIfBuilt();

        _isBuilt = true;

        return SystemScheduler.Build(_systems);
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException(
                "System schedule builder has already been built.");
        }
    }
}
