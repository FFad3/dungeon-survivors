using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Entities;

public interface IEntityBuilder
{
    public Entity Instance { get; }
    IEntityBuilder With<T>(T component) where T : struct;
}

internal sealed class EntityBuilder(Entity entity, ComponentManager componentManager) : IEntityBuilder
{
    public Entity Instance => entity;

    public IEntityBuilder With<T>(T component) where T : struct
    {
        componentManager.Set(entity, component);
        return this;
    }
}