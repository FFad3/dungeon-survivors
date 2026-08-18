using DungeonSurvivors.Engine.Worlds2.ECS.Actors;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Queries;

/// <summary>Callback invoked per matched entity during <see cref="Query.ForEach"/>.</summary>
public delegate void QueryAction(ActorRef actor);

/// <summary>
/// Fluent filter over archetypes by component mask. <see cref="With{T}"/> builds the required
/// (all) mask, <see cref="Any{T}"/> the at-least-one mask, <see cref="Without{T}"/> the excluded
/// mask; enumeration walks only the matching archetypes' rows. A query can be reused — each call
/// re-evaluates against the world's current archetypes.
///
/// Iteration constraint: structural changes (add/remove/create/destroy) during enumeration are not
/// supported and invalidate outstanding component refs. Mutating component *values* is fine.
/// </summary>
public sealed class Query
{
    private readonly EcsWorld _world;

    private ComponentSignature _all;
    private ComponentSignature _any;
    private ComponentSignature _none;

    internal Query(EcsWorld world) => _world = world;

    /// <summary>Requires the entity to have <typeparamref name="T"/> (added to the "all" mask).</summary>
    public Query With<T>() where T : struct
    {
        _all = _all.With(IdOf<T>());
        return this;
    }

    /// <summary>Requires the entity to have at least one of the "any"-listed components.</summary>
    public Query Any<T>() where T : struct
    {
        _any = _any.With(IdOf<T>());
        return this;
    }

    /// <summary>Excludes entities that have <typeparamref name="T"/> (added to the "none" mask).</summary>
    public Query Without<T>() where T : struct
    {
        _none = _none.With(IdOf<T>());
        return this;
    }

    /// <summary>Total number of entities matching the query.</summary>
    public int Count()
    {
        var total = 0;
        foreach (var archetype in _world.Archetypes.Matching(_all, _any, _none))
            total += archetype.Count;

        return total;
    }

    /// <summary>Invokes <paramref name="action"/> once per matching entity.</summary>
    public void ForEach(QueryAction action)
    {
        ArgumentNullException.ThrowIfNull(action);

        foreach (var archetype in _world.Archetypes.Matching(_all, _any, _none))
        {
            for (var row = 0; row < archetype.Count; row++)
                action(new ActorRef(_world, archetype.ActorAt(row)));
        }
    }

    /// <summary>Lazily enumerates the matching entities.</summary>
    public IEnumerable<ActorRef> Actors()
    {
        foreach (var archetype in _world.Archetypes.Matching(_all, _any, _none))
        {
            for (var row = 0; row < archetype.Count; row++)
                yield return new ActorRef(_world, archetype.ActorAt(row));
        }
    }

    private ComponentId IdOf<T>() where T : struct => _world.Components.Get<T>().Id;
}
