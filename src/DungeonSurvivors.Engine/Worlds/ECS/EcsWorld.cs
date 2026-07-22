using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

internal sealed class EcsWorld : IEcsWorld
{
    private readonly ActorRegistry _actors = new();
    private readonly ComponentStorage _components = new();

    public ActorQuery<T> Query<T>() where T : struct => new(this, _components.FindPoolOrEmpty<T>());

    public ActorQuery<T1, T2> Query<T1, T2>() where T1 : struct where T2 : struct
        => new(
            this,
            _components.FindPoolOrEmpty<T1>(),
            _components.FindPoolOrEmpty<T2>()
        );

    public ActorQuery<T1, T2, T3> Query<T1, T2, T3>() where T1 : struct where T2 : struct where T3 : struct
        => new(
            this,
            _components.FindPoolOrEmpty<T1>(),
            _components.FindPoolOrEmpty<T2>(),
            _components.FindPoolOrEmpty<T3>()
        );

    public ActorQuery<T1, T2, T3, T4> Query<T1, T2, T3, T4>() where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        => new(
            this,
            _components.FindPoolOrEmpty<T1>(),
            _components.FindPoolOrEmpty<T2>(),
            _components.FindPoolOrEmpty<T3>(),
            _components.FindPoolOrEmpty<T4>()
        );

    public void Add<T>(Actor actor, in T component) where T : struct
    {
        EnsureAlive(actor);
        _components.Add(actor, in component);
    }

    public void Set<T>(Actor actor, in T component) where T : struct
    {
        EnsureAlive(actor);
        _components.Set(actor, in component);
    }

    public bool Has<T>(Actor actor) where T : struct
        => IsAlive(actor) && _components.Has<T>(actor);

    public ref T Get<T>(Actor actor) where T : struct
    {
        EnsureAlive(actor);
        return ref _components.Get<T>(actor);
    }

    public bool Remove<T>(Actor actor) where T : struct
        => IsAlive(actor) && _components.Remove<T>(actor);

    public ActorBuilder CreateActor() => new(this);
    internal Actor CreateActorCore() => _actors.Create();

    private void EnsureAlive(Actor actor)
    {
        if (!IsAlive(actor))
            throw new InvalidOperationException($"Actor {actor} is not alive.");
    }

    public bool IsAlive(Actor actor) => _actors.IsAlive(actor);

    public bool DestroyActor(Actor actor)
    {
        if (!IsAlive(actor))
            return false;

        _components.RemoveAll(actor);
        return _actors.Destroy(actor);
    }
}