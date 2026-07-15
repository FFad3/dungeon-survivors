using DungeonSurvivors.Engine.Games;

namespace DungeonSurvivors.Engine.Systems;

internal sealed class SystemRegistry : ISystemRegistry
{
    private readonly IReadOnlyList<SystemDescriptor> _systems;

    public SystemRegistry(IReadOnlyList<SystemDescriptor> systems)
    {
        _systems = systems;
    }

    public IReadOnlyList<SystemDescriptor> Descriptors => _systems;
}