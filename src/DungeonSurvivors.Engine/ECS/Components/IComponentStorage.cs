using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

public interface IComponentStorage
{
    Type ComponentType { get; }
    int Count { get; }
    bool Has(Entity entity);
    void Remove(Entity entity);
    void Clear();
    ref Entity EntityAt(int index);
}

public interface IComponentStorage<T> : IComponentStorage
    where T : struct
{
    void Set(Entity entity, T component);
    ref T Get(Entity entity);
    ComponentView<T> View();
    ref T ComponentAt(int index);
}