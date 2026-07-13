using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal interface IComponentPool
{
    int Count { get; }
    ReadOnlySpan<Entity> Entities { get; }
    bool Has(Entity entity);
    bool Remove(Entity entity);
    Entity EntityAt(int index);
}