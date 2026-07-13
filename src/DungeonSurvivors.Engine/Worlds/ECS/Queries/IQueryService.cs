namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

public interface IQueryService
{
    EntityQuery<T1> With<T1>()
        where T1 : struct;

    EntityQuery<T1, T2> With<T1, T2>()
        where T1 : struct
        where T2 : struct;

    EntityQuery<T1, T2, T3> With<T1, T2, T3>()
        where T1 : struct
        where T2 : struct
        where T3 : struct;

    EntityQuery<T1, T2, T3, T4> With<T1, T2, T3, T4>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct;
}