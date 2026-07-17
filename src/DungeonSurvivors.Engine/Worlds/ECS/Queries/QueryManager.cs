using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

internal sealed class QueryManager : IQueryService
{
    private readonly ComponentManager _componentManager;

    public QueryManager(ComponentManager componentManager)
    {
        _componentManager = componentManager;
    }

    public EntityQuery<T1> With<T1>() where T1 : struct => new(_componentManager.GetStorage<T1>());

    public EntityQuery<T1, T2> With<T1, T2>()
        where T1 : struct
        where T2 : struct =>
        new(
            _componentManager.GetStorage<T1>(),
            _componentManager.GetStorage<T2>()
        );

    public EntityQuery<T1, T2, T3> With<T1, T2, T3>()
        where T1 : struct
        where T2 : struct
        where T3 : struct =>
        new(
            _componentManager.GetStorage<T1>(),
            _componentManager.GetStorage<T2>(),
            _componentManager.GetStorage<T3>()
        );

    public EntityQuery<T1, T2, T3, T4> With<T1, T2, T3, T4>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct =>
        new(
            _componentManager.GetStorage<T1>(),
            _componentManager.GetStorage<T2>(),
            _componentManager.GetStorage<T3>(),
            _componentManager.GetStorage<T4>()
        );
}