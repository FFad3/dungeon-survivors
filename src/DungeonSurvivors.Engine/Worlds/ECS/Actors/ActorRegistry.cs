using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

internal sealed class ActorRegistry : IActorRegistry
{
    private readonly ActorManager _actorManager;
    private readonly ComponentManager _componentManager;

    internal ActorRegistry(
        ActorManager actorManager,
        ComponentManager componentManager)
    {
        _actorManager = actorManager;
        _componentManager = componentManager;
    }

    public int Count => _actorManager.Count;

    public Actor Create()
    {
        return _actorManager.Create();
    }

    public bool Destroy(Actor actor)
    {
        if (!_actorManager.IsAlive(actor))
            return false;

        _componentManager.RemoveAll(actor);
        _actorManager.Destroy(actor);

        return true;
    }

    public bool IsAlive(Actor actor) => _actorManager.IsAlive(actor);
}