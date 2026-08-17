namespace DungeonSurvivors.Engine.Worlds2.ECS.Actors;

public readonly struct ActorRef
{
    private readonly EcsWorld _world;
    public Actor Actor { get; }

    internal ActorRef(EcsWorld world, Actor actor)
    {
        _world = world;
        Actor = actor;
    }

    public bool IsAlive() => _world.IsAlive(Actor);
    public bool Has<T>() where T : struct => _world.Has<T>(Actor);
    public bool Has<T>(in T component) where T : struct => _world.Has(Actor, component);
    public ref T Get<T>() where T : struct => ref _world.Get<T>(Actor);
    public void Set<T>(in T component) where T : struct => _world.Set(Actor, component);
    public void Remove<T>() where T : struct => _world.Remove<T>(Actor);
    public void Destroy() => _world.Destroy(Actor);
}