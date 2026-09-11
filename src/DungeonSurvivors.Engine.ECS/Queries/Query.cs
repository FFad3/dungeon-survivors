using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Queries;

public readonly record struct Query
{
    private readonly QueryExecutor _executor;
    private readonly ComponentSignature _all;
    private readonly ComponentSignature _none;

    internal Query(QueryExecutor executor)
        : this(
            executor,
            ComponentSignature.Empty,
            ComponentSignature.Empty)
    {
    }

    private Query(
        QueryExecutor executor,
        ComponentSignature all,
        ComponentSignature none
    )
    {
        _all = all;
        _none = none;
        _executor = executor;
    }

    public Query With<T>() where T : struct, IComponent
    {
        var componentId = _executor.GetComponentId<T>();
        var all = _all.With(componentId);

        if (all.Overlaps(_none))
            throw new InvalidOperationException(
                $"Component {typeof(T).Name} is already excluded.");

        return new Query(_executor, all, _none);
    }

    public Query Without<T>() where T : struct, IComponent
    {
        var componentId = _executor.GetComponentId<T>();
        var none = _none.With(componentId);

        if (none.Overlaps(_all))
            throw new InvalidOperationException(
                $"Component {typeof(T).Name} is already required.");

        return new Query(_executor, _all, none);
    }

    #region Queries

    public void ForEach<T1>(ComponentBatchAction<T1> action)
        where T1 : struct, IComponent
    {
        var instance = With<T1>();
        _executor.Execute(instance, action);
    }

    public void ForEach<T1, T2>(ComponentBatchAction<T1, T2> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        var instance = With<T1>().With<T2>();
        _executor.Execute(instance, action);
    }

    public void ForEach<T1, T2, T3>(ComponentBatchAction<T1, T2, T3> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        var instance = With<T1>().With<T2>().With<T3>();
        _executor.Execute(instance, action);
    }

    public void ForEach<T1, T2, T3, T4>(ComponentBatchAction<T1, T2, T3, T4> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        var instance = With<T1>().With<T2>().With<T3>().With<T4>();
        _executor.Execute(instance, action);
    }

    #endregion

    public bool Matches(ComponentSignature signature)
        => signature.ContainsAll(_all)
           && !signature.Overlaps(_none);
}