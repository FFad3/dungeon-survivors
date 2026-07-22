namespace DungeonSurvivors.Engine.Systems;

internal interface ISystemScheduler
{
    SystemSchedule Get(UpdateStage stage);
}

/// <summary>
/// Partitions the registered systems into one <see cref="SystemSchedule"/>
/// per <see cref="UpdateStage"/>. Built once at startup; at runtime it is a
/// frozen O(1) lookup that the loop drives with a per-stage cadence.
/// </summary>
internal sealed class SystemScheduler : ISystemScheduler
{
    private readonly Dictionary<UpdateStage, SystemSchedule> _byStage;

    private SystemScheduler(Dictionary<UpdateStage, SystemSchedule> byStage)
        => _byStage = byStage;

    public SystemSchedule Get(UpdateStage stage) => _byStage[stage];

    public static SystemScheduler Build(IReadOnlyList<SystemDescriptor> descriptors)
    {
        var byStage = new Dictionary<UpdateStage, SystemSchedule>();

        // Pre-seed every stage so Get() never misses, even for empty stages.
        foreach (UpdateStage stage in Enum.GetValues<UpdateStage>())
        {
            byStage[stage] = new SystemSchedule([]);
        }

        foreach (var group in descriptors.GroupBy(descriptor => descriptor.Stage))
        {
            IEngineSystem[] systems = group
                .OrderBy(descriptor => descriptor.Order)
                .Select(descriptor => descriptor.System)
                .ToArray();

            byStage[group.Key] = new SystemSchedule(systems);
        }

        return new SystemScheduler(byStage);
    }
}
