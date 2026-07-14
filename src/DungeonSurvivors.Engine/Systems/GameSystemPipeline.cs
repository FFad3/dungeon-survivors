using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Systems;

internal sealed class GameSystemPipeline : IGameSystemPipeline
{
    private readonly IReadOnlyList<IGameSystem> _systems;

    public GameSystemPipeline( IReadOnlyList<IGameSystem> systems)
    {
        _systems = systems ?? throw new ArgumentNullException(nameof(systems));
    }

    public void Update(
        IWorld world,
        float deltaTime)
    {
        ArgumentNullException.ThrowIfNull(world);

        foreach (var system in _systems)
        {
            system.Update(world, deltaTime);
        }
    }
}