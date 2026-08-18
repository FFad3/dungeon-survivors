using System.Diagnostics.CodeAnalysis;
using DungeonSurvivors.Engine.Utils;
using DungeonSurvivors.Engine.Worlds2.ECS.Actors;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

/// <summary>
/// Result of removing a row via swap-back. When <see cref="Moved"/> is true the last row was
/// moved into the freed slot, and <see cref="MovedActor"/> is the entity now occupying that row
/// index — the caller must patch its <c>ActorLocation.Index</c> to the removed row.
/// </summary>
internal readonly record struct RowRemoval(bool Moved, Actor MovedActor);

/// <summary>
/// A table of entities that all share the exact same component set (<see cref="Signature"/>).
/// Stores one parallel column per non-tag component (keyed by component <see cref="Type"/>) plus a
/// row-aligned actor list; row <c>i</c> across every column and <see cref="ActorAt"/> is one entity.
/// Caches structural-change edges as direct references to neighbour archetypes, so add/remove is an
/// O(1) reference lookup after the first transition. The archetype is identified by its signature —
/// there is no separate id.
/// </summary>
internal sealed class Archetype
{
    private readonly DenseArray<Actor> _actors;
    private readonly Dictionary<Type, IComponentStorage> _columns;

    private readonly Dictionary<ComponentId, Archetype> _addEdges = new();
    private readonly Dictionary<ComponentId, Archetype> _removeEdges = new();

    public ComponentSignature Signature { get; }

    /// <summary>Number of rows (entities) currently stored.</summary>
    public int Count => _actors.Count;

    public Archetype(
        ComponentSignature signature,
        IReadOnlyDictionary<Type, IComponentStorage> columns,
        int initialCapacity = 16)
    {
        Signature = signature;
        _actors = new DenseArray<Actor>(initialCapacity);
        _columns = new Dictionary<Type, IComponentStorage>(columns);
    }

    // ---- membership ------------------------------------------------------

    /// <summary>Whether this archetype's set includes the component (tags included).</summary>
    public bool Has(ComponentId component) => Signature.Contains(component);

    /// <summary>Whether this archetype stores data for the component type (true for non-tags it holds).</summary>
    public bool HasColumn(Type componentType) => _columns.ContainsKey(componentType);

    /// <summary>The storage column for a non-tag component type. Throws if absent or a tag.</summary>
    public IComponentStorage Storage(Type componentType)
    {
        if (_columns.TryGetValue(componentType, out var storage))
            return storage;

        throw new KeyNotFoundException($"Archetype has no column for '{componentType}'.");
    }

    // ---- row management --------------------------------------------------

    /// <summary>Appends a row for <paramref name="actor"/> (every column default-initialised) and returns its index.</summary>
    public int Add(Actor actor)
    {
        var row = _actors.Add(actor);

        foreach (var column in _columns.Values)
            column.AddDefault();

        return row;
    }

    /// <summary>Removes the row via swap-back across the actor list and every column; see <see cref="RowRemoval"/>.</summary>
    public RowRemoval RemoveSwapBack(int row)
    {
        if ((uint)row >= (uint)_actors.Count)
            throw new ArgumentOutOfRangeException(nameof(row));

        var lastRow = _actors.Count - 1;
        var movedActor = _actors[lastRow];

        foreach (var column in _columns.Values)
            column.RemoveSwapBack(row);

        _actors.RemoveSwapBack(row);

        var moved = row != lastRow;
        return new RowRemoval(moved, moved ? movedActor : default);
    }

    /// <summary>The entity currently stored at <paramref name="row"/>.</summary>
    public Actor ActorAt(int row)
    {
        if ((uint)row >= (uint)_actors.Count)
            throw new ArgumentOutOfRangeException(nameof(row));

        return _actors[row];
    }

    /// <summary>
    /// Appends a row in <paramref name="destination"/> for the actor at <paramref name="row"/>,
    /// copying the components common to both archetypes (by type); returns the destination row.
    /// The caller sets any component unique to the destination and removes the source row.
    /// </summary>
    public int CopyRowTo(Archetype destination, int row)
    {
        var destinationRow = destination._actors.Add(ActorAt(row));

        foreach (var (componentType, destinationColumn) in destination._columns)
        {
            if (_columns.TryGetValue(componentType, out var sourceColumn))
                sourceColumn.CopyTo(row, destinationColumn);
            else
                destinationColumn.AddDefault();
        }

        return destinationRow;
    }

    // ---- transition edge cache ------------------------------------------

    public bool TryGetAddEdge(ComponentId component, [MaybeNullWhen(false)] out Archetype destination) =>
        _addEdges.TryGetValue(component, out destination);

    public void SetAddEdge(ComponentId component, Archetype destination) =>
        _addEdges[component] = destination;

    public bool TryGetRemoveEdge(ComponentId component, [MaybeNullWhen(false)] out Archetype destination) =>
        _removeEdges.TryGetValue(component, out destination);

    public void SetRemoveEdge(ComponentId component, Archetype destination) =>
        _removeEdges[component] = destination;
}
