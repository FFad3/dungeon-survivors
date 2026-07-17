using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

public interface IActorManager
{
    int Count { get; }
    Actor Create();
    bool Destroy(Actor actor);
    bool IsAlive(Actor actor);
}

internal sealed class ActorManager : IActorManager
{
    private readonly ActorPool _actorPool;
    private readonly ComponentManager _componentManager;

    internal ActorManager(
        ActorPool actorPool,
        ComponentManager componentManager)
    {
        _actorPool = actorPool;
        _componentManager = componentManager;
    }

    public int Count => _actorPool.Count;

    public Actor Create()
    {
        return _actorPool.Create();
    }

    public bool Destroy(Actor actor)
    {
        if (!_actorPool.IsAlive(actor))
            return false;

        _componentManager.RemoveAll(actor);
        _actorPool.Destroy(actor);

        return true;
    }

    public bool IsAlive(Actor actor) => _actorPool.IsAlive(actor);
}