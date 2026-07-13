using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

public readonly struct EntityBuilder
{
    private readonly IComponentStore _components;

    internal EntityBuilder(Entity entity, IComponentStore components)
    {
        Entity = entity;
        _components = components;
    }

    public Entity Entity { get; }

    public EntityBuilder With<T>(in T component)
        where T : struct
    {
        _components.Add(Entity, component);
        return this;
    }

    public Entity Build()
    {
        return Entity;
    }
}