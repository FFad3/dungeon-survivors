using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Entities;

public readonly struct EntityRef
{
    private readonly World _world;
    public Entity Entity { get; }

    internal EntityRef(World world, Entity entity)
    {
        _world = world;
        Entity = entity;
    }

    public bool Has<T>() where T : struct, IComponent => _world.Has<T>(Entity);
    public ref T Get<T>() where T : struct, IComponent => ref _world.Get<T>(Entity);

    public EntityRef Set<T>(in T component) where T : struct, IComponent
    {
        _world.Set(Entity, component);
        return this;
    }

    public void Remove<T>() where T : struct, IComponent => _world.Remove<T>(Entity);
    public bool Destroy() => _world.Destroy(Entity);
}