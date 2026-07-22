using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsWorldQueries
{
    ActorQuery<T> Query<T>()
        where T : struct;

    ActorQuery<T1, T2> Query<T1, T2>()
        where T1 : struct
        where T2 : struct;

    ActorQuery<T1, T2, T3> Query<T1, T2, T3>()
        where T1 : struct
        where T2 : struct
        where T3 : struct;

    ActorQuery<T1, T2, T3, T4> Query<T1, T2, T3, T4>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct;
}