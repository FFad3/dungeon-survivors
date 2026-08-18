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
/// Stores one parallel column per non-tag component plus a row-aligned list of actors; row
/// <c>i</c> across every column and <see cref="ActorAt"/> is one entity. Caches structural-change
/// edges to neighbour archetypes so add/remove is an O(1) id lookup after the first transition.
/// Columns are supplied pre-built by the <see cref="ArchetypeRegistry"/>; this type never
/// creates storage itself.
/// </summary>
internal sealed class Archetype
{
    private readonly DenseArray<Actor> _actors;
    private readonly Dictionary<ComponentId, IComponentStorage> _columns;

    private readonly Dictionary<ComponentId, ArchetypeId> _addEdges = new();
    private readonly Dictionary<ComponentId, ArchetypeId> _removeEdges = new();

    public ArchetypeId Id { get; }
    public ComponentSignature Signature { get; }

    /// <summary>Number of rows (entities) currently stored.</summary>
    public int Count => _actors.Count;

    /// <param name="columns">
    /// The non-tag components this archetype stores, mapped to their pre-built storage columns.
    /// Tag components appear in <paramref name="signature"/> but have no column here.
    /// </param>
    public Archetype(
        ArchetypeId id,
        ComponentSignature signature,
        IReadOnlyDictionary<ComponentId, IComponentStorage> columns,
        int initialCapacity = 16)
    {
        Id = id;
        Signature = signature;
        _actors = new DenseArray<Actor>(initialCapacity);
        _columns = new Dictionary<ComponentId, IComponentStorage>(columns);
    }

    // ---- membership ------------------------------------------------------

    /// <summary>Whether this archetype's set includes the component (tags included).</summary>
    public bool Has(ComponentId component) => Signature.Contains(component);

    /// <summary>Whether this archetype stores data for the component (true for non-tags it holds).</summary>
    public bool HasColumn(ComponentId component) => _columns.ContainsKey(component);

    /// <summary>The storage column for a non-tag component. Throws if the component is absent or a tag.</summary>
    public IComponentStorage Storage(ComponentId component)
    {
        if (_columns.TryGetValue(component, out var storage))
            return storage;

        throw new KeyNotFoundException($"Archetype {Id} has no column for component id {component.Value}.");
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

    /// <summary>
    /// Removes the row at <paramref name="row"/> via swap-back across the actor list and every
    /// column, keeping them aligned. See <see cref="RowRemoval"/> for the moved-entity patch.
    /// </summary>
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
    /// Appends a new row in <paramref name="destination"/> for the actor at <paramref name="row"/>,
    /// copying the components common to both archetypes. Returns the destination row index. The
    /// caller sets any component unique to the destination and then removes the source row.
    /// </summary>
    public int CopyRowTo(Archetype destination, int row)
    {
        var destinationRow = destination._actors.Add(ActorAt(row));

        // Fill every destination column exactly once, keeping it row-aligned with its actor list:
        // copy the value for components shared with this archetype, default the rest (the newly
        // added component is set by the caller). Components only in the source are simply dropped.
        foreach (var (componentId, destinationColumn) in destination._columns)
        {
            if (_columns.TryGetValue(componentId, out var sourceColumn))
                sourceColumn.CopyTo(row, destinationColumn);
            else
                destinationColumn.AddDefault();
        }

        return destinationRow;
    }

    // ---- transition edge cache ------------------------------------------

    public bool TryGetAddEdge(ComponentId component, out ArchetypeId destination) =>
        _addEdges.TryGetValue(component, out destination);

    public void SetAddEdge(ComponentId component, ArchetypeId destination) =>
        _addEdges[component] = destination;

    public bool TryGetRemoveEdge(ComponentId component, out ArchetypeId destination) =>
        _removeEdges.TryGetValue(component, out destination);

    public void SetRemoveEdge(ComponentId component, ArchetypeId destination) =>
        _removeEdges[component] = destination;
}
