using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Queries;

public sealed class QueryBuilder
{
    private readonly QuerySystem _system;
    private readonly HashSet<Type> _all = [];
    private readonly HashSet<Type> _none = [];

    internal QueryBuilder(QuerySystem system)
    {
        _system = system;
    }

    public QueryBuilder With<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (_none.Contains(type))
            throw new InvalidOperationException($"Component {type.Name} is already excluded.");

        if (!_all.Add(type))
            throw new InvalidOperationException($"Component {type.Name} is already required.");

        return this;
    }

    public QueryBuilder Without<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (_all.Contains(type))
            throw new InvalidOperationException($"Component {type.Name} is already required.");

        if (!_none.Add(type))
            throw new InvalidOperationException($"Component {type.Name} is already excluded.");

        return this;
    }

    public Query Build() => _system.CreateQuery(_all, _none);
    
    public void ForEach<T1>(ComponentBatchAction<T1> action)
        where T1 : struct, IComponent
        => Build().ForEach(action);

    public void ForEach<T1, T2>(ComponentBatchAction<T1, T2> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        => Build().ForEach(action);

    public void ForEach<T1, T2, T3>(ComponentBatchAction<T1, T2, T3> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        => Build().ForEach(action);

    public void ForEach<T1, T2, T3, T4>(ComponentBatchAction<T1, T2, T3, T4> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        => Build().ForEach(action);
}

public readonly record struct Query
{
    private readonly QuerySystem _system;
    internal QuerySignature Signature { get; }

    internal Query(QuerySystem system, QuerySignature signature)
    {
        _system = system;
        Signature = signature;
    }

    #region Queries

    public void ForEach<T1>(ComponentBatchAction<T1> action)
        where T1 : struct, IComponent
        => _system.Execute(this, action);

    public void ForEach<T1, T2>(ComponentBatchAction<T1, T2> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        => _system.Execute(this, action);

    public void ForEach<T1, T2, T3>(ComponentBatchAction<T1, T2, T3> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        => _system.Execute(this, action);

    public void ForEach<T1, T2, T3, T4>(ComponentBatchAction<T1, T2, T3, T4> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
        => _system.Execute(this, action);

    #endregion
}