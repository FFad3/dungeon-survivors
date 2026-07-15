using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

public interface IComponentStore
{
    int ComponentCount { get; }
    int PoolCount { get; }
    void Add<T>(Actor actor, in T component) where T : struct;
    bool Has<T>(Actor actor) where T : struct;
    ref T Get<T>(Actor actor) where T : struct;
    bool Remove<T>(Actor actor) where T : struct;
}