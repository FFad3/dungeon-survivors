using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

public interface IComponentStore
{
    int ComponentCount { get; }
    int PoolCount { get; }
    void Add<T>(Actor actor, in T component) where T : struct;
    bool Has<T>(Actor actor) where T : struct;
    ref T Get<T>(Actor actor) where T : struct;
    bool Remove<T>(Actor actor) where T : struct;
}

internal class ComponentStore : IComponentStore
{
    private readonly ActorPool _actorPool;
    private readonly ComponentManager _componentManager;

    public ComponentStore(ActorPool actorPool, ComponentManager componentManager)
    {
        _actorPool = actorPool;
        _componentManager = componentManager;
    }

    public int ComponentCount => _componentManager.ComponentCount;
    public int PoolCount => _componentManager.PoolsCount;

    public void Add<T>(Actor actor, in T component) where T : struct
    {
        EnsureAlive(actor);
        _componentManager.Add(actor, component);
    }

    public bool Has<T>(Actor actor) where T : struct
    {
        if (!_actorPool.IsAlive(actor))
            return false;

        return _componentManager.Has<T>(actor);
    }

    public ref T Get<T>(Actor actor) where T : struct
    {
        EnsureAlive(actor);

        return ref _componentManager.Get<T>(actor);
    }

    public bool Remove<T>(Actor actor) where T : struct
    {
        if (!_actorPool.IsAlive(actor))
            return false;

        return _componentManager.Remove<T>(actor);
    }

    private void EnsureAlive(Actor actor)
    {
        if (!_actorPool.IsAlive(actor))
        {
            throw new InvalidOperationException($"Entity {actor} is not alive.");
        }
    }
}