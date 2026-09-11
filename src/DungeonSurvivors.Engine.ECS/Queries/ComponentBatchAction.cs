using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Queries;

public delegate void ComponentBatchAction<T1>(
    ReadOnlySpan<Entity> entities,
    Span<T1> components1)
    where T1 : struct, IComponent;

public delegate void ComponentBatchAction<T1, T2>(
    ReadOnlySpan<Entity> entities,
    Span<T1> components1,
    Span<T2> components2)
    where T1 : struct, IComponent
    where T2 : struct, IComponent;

public delegate void ComponentBatchAction<T1, T2, T3>(
    ReadOnlySpan<Entity> entities,
    Span<T1> components1,
    Span<T2> components2,
    Span<T3> components3)
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent;

public delegate void ComponentBatchAction<T1, T2, T3, T4>(
    ReadOnlySpan<Entity> entities,
    Span<T1> components1,
    Span<T2> components2,
    Span<T3> components3,
    Span<T4> components4)
    where T1 : struct, IComponent
    where T2 : struct, IComponent
    where T3 : struct, IComponent
    where T4 : struct, IComponent;