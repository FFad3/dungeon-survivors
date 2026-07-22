using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsWorldComponents
{
    void Add<T>(Actor actor, in T component) where T : struct;
    void Set<T>(Actor actor, in T component) where T : struct;
    bool Has<T>(Actor actor) where T : struct;
    ref T Get<T>(Actor actor) where T : struct;
    bool Remove<T>(Actor actor) where T : struct;
}