using DungeonSurvivors.Engine.ECS.Archetypes;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Queries;

internal class QueryExecutor
{
    private readonly ComponentRegistry _components;
    private readonly QueryCache _cache;

    internal QueryExecutor(ComponentRegistry components, ArchetypeRegistry archetypeRegistry)
    {
        _components = components;
        _cache = new QueryCache(archetypeRegistry);
    }

    public void Execute<T1>(Query query, ComponentBatchAction<T1> action) where T1 : struct, IComponent
    {
        var archetypes = _cache.GetMatching(query);
        var componentId1 = GetComponentId<T1>();
        for (int i = 0; i < archetypes.Length; i++)
        {
            var archetype = archetypes[i];
            var entities = archetype.EntitiesAsSpan();
            var components1 = archetype.GetComponents<T1>(componentId1).AsSpan();

            action(
                entities,
                components1
            );
        }
    }

    public void Execute<T1, T2>(Query query, ComponentBatchAction<T1, T2> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
    {
        var archetypes = _cache.GetMatching(query);
        var componentId1 = GetComponentId<T1>();
        var componentId2 = GetComponentId<T2>();

        for (int i = 0; i < archetypes.Length; i++)
        {
            var archetype = archetypes[i];
            var entities = archetype.EntitiesAsSpan();
            var components1 = archetype.GetComponents<T1>(componentId1).AsSpan();
            var components2 = archetype.GetComponents<T2>(componentId2).AsSpan();

            action(
                entities,
                components1,
                components2
            );
        }
    }

    public void Execute<T1, T2, T3>(
        Query query,
        ComponentBatchAction<T1, T2, T3> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
    {
        var archetypes = _cache.GetMatching(query);
        var componentId1 = GetComponentId<T1>();
        var componentId2 = GetComponentId<T2>();
        var componentId3 = GetComponentId<T3>();

        for (int i = 0; i < archetypes.Length; i++)
        {
            var archetype = archetypes[i];
            var entities = archetype.EntitiesAsSpan();
            var components1 = archetype.GetComponents<T1>(componentId1).AsSpan();
            var components2 = archetype.GetComponents<T2>(componentId2).AsSpan();
            var components3 = archetype.GetComponents<T3>(componentId3).AsSpan();

            action(
                entities,
                components1,
                components2,
                components3
            );
        }
    }

    public void Execute<T1, T2, T3, T4>(
        Query query,
        ComponentBatchAction<T1, T2, T3, T4> action)
        where T1 : struct, IComponent
        where T2 : struct, IComponent
        where T3 : struct, IComponent
        where T4 : struct, IComponent
    {
        var archetypes = _cache.GetMatching(query);

        var componentId1 = GetComponentId<T1>();
        var componentId2 = GetComponentId<T2>();
        var componentId3 = GetComponentId<T3>();
        var componentId4 = GetComponentId<T4>();

        for (int i = 0; i < archetypes.Length; i++)
        {
            var archetype = archetypes[i];

            var entities = archetype.EntitiesAsSpan();
            var components1 = archetype.GetComponents<T1>(componentId1).AsSpan();
            var components2 = archetype.GetComponents<T2>(componentId2).AsSpan();
            var components3 = archetype.GetComponents<T3>(componentId3).AsSpan();
            var components4 = archetype.GetComponents<T4>(componentId4).AsSpan();

            action(
                entities,
                components1,
                components2,
                components3,
                components4
            );
        }
    }

    internal ComponentId GetComponentId<T>() where T : struct, IComponent => _components.GetId<T>();
}