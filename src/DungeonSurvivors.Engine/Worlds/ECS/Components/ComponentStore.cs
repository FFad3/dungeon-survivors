using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentStore : IComponentStore
{
    private readonly ActorManager _actorManager;
    private readonly ComponentManager _componentManager;

    public ComponentStore(ActorManager actorManager, ComponentManager componentManager)
    {
        _actorManager = actorManager;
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
        if (!_actorManager.IsAlive(actor))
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
        if (!_actorManager.IsAlive(actor))
            return false;

        return _componentManager.Remove<T>(actor);
    }

    private void EnsureAlive(Actor actor)
    {
        if (!_actorManager.IsAlive(actor))
        {
            throw new InvalidOperationException($"Entity {actor} is not alive.");
        }
    }
}