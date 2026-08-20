namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

public readonly struct EntityRef
{
    private readonly WorldState _world;
    public Entity Entity { get; }

    internal EntityRef(WorldState world, Entity entity)
    {
        _world = world;
        Entity = entity;
    }

    public bool IsAlive() => _world.IsAlive(Entity);
    public bool Has<T>() where T : struct => _world.Has<T>(Entity);
    public bool Contains<T>(in T component) where T : struct => _world.Contains(Entity, component);
    public ref T Get<T>() where T : struct => ref _world.Get<T>(Entity);

    public EntityRef Set<T>(in T component) where T : struct
    {
        _world.Set(Entity, component);
        return this;
    }

    public void Remove<T>() where T : struct => _world.Remove<T>(Entity);
    public bool Destroy() => _world.Destroy(Entity);
}