using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

public readonly struct ActorView
{
    private readonly IEcsWorld _ecs;

    public ActorView(Actor actor, IEcsWorld ecs)
    {
        Actor = actor;
        _ecs = ecs;
    }

    public Actor Actor { get; }
    public bool IsAlive => _ecs.IsAlive(Actor);
    public bool Has<T>() where T : struct => _ecs.Has<T>(Actor);
    public ref T Get<T>() where T : struct => ref _ecs.Get<T>(Actor);
    public void Add<T>(in T component) where T : struct => _ecs.Add(Actor, component);
    public void Set<T>(in T component) where T : struct => _ecs.Set(Actor, component);
    public bool Remove<T>() where T : struct => _ecs.Remove<T>(Actor);
}