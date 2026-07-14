using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

internal sealed class GameBuilder : IGameBuilder
{
    private readonly List<IGameSystem> _systems = [];

    public void RegisterSystem(IGameSystem system)
    {
        ArgumentNullException.ThrowIfNull(system);

        _systems.Add(system);
    }

    public IReadOnlyList<IGameSystem> Build()
    {
        return _systems;
    }
}