using DungeonSurvivors.Engine.ECS.Archetypes;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Queries;

internal class QuerySystem
{
    private readonly ComponentRegistry _components;
    private readonly QueryCache _cache;

    public QuerySystem(ComponentRegistry components,ArchetypeRegistry archetypes)
    {
        _components = components;
        _cache = new QueryCache(archetypes);
    }

    public void Execute<T1>(Query query, ComponentBatchAction<T1> action) where T1 : struct, IComponent
    {
        var componentId1 = _components.GetId<T1>();

        var signature = query.Signature
            .Require(componentId1);

        var archetypes = _cache.GetMatching(signature);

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
        var componentId1 = _components.GetId<T1>();
        var componentId2 = _components.GetId<T2>();

        var signature = query.Signature
            .Require(componentId1)
            .Require(componentId2);

        var archetypes = _cache.GetMatching(signature);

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
        var componentId1 = _components.GetId<T1>();
        var componentId2 = _components.GetId<T2>();
        var componentId3 = _components.GetId<T3>();

        var signature = query.Signature
            .Require(componentId1)
            .Require(componentId2)
            .Require(componentId3);

        var archetypes = _cache.GetMatching(signature);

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
        var componentId1 = _components.GetId<T1>();
        var componentId2 = _components.GetId<T2>();
        var componentId3 = _components.GetId<T3>();
        var componentId4 = _components.GetId<T4>();

        var signature = query.Signature
            .Require(componentId1)
            .Require(componentId2)
            .Require(componentId4)
            .Require(componentId3);

        var archetypes = _cache.GetMatching(signature);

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

    internal Query CreateQuery(IEnumerable<Type> required, IEnumerable<Type> excluded)
    {
        var all = ComponentSignature.Empty;
        var none = ComponentSignature.Empty;

        foreach (var type in required)
            all = all.With(_components.GetId(type));

        foreach (var type in excluded)
            none = none.With(_components.GetId(type));

        return new Query(this, new QuerySignature(all, none));
    }
}