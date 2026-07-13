using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

public interface IComponentStore
{
    public int ComponentCount { get; }
    public int PoolCount { get; }
    void Add<T>(Entity entity, in T component) where T : struct;
    bool Has<T>(Entity entity) where T : struct;
    ref T Get<T>(Entity entity) where T : struct;
    bool Remove<T>(Entity entity) where T : struct;
}