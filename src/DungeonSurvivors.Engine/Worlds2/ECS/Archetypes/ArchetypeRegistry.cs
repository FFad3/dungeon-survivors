using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

/// <summary>
/// Owns every archetype and the mapping between a component mask, its <see cref="ArchetypeId"/>,
/// and the <see cref="Archetype"/> instance (id value == list index). Creates archetypes and their
/// columns lazily on first use and answers query matching. The empty archetype (id 0) always
/// exists as the initial location for freshly created entities.
/// </summary>
internal sealed class ArchetypeRegistry
{
    private readonly ComponentStorageRegistry _storages;

    private readonly List<Archetype> _archetypes = new();
    private readonly Dictionary<ComponentSignature, ArchetypeId> _idBySignature = new();

    public ArchetypeRegistry(ComponentStorageRegistry storages)
    {
        _storages = storages;

        Empty = new Archetype(ArchetypeId.Empty, default, new Dictionary<ComponentId, IComponentStorage>());
        _archetypes.Add(Empty);
        _idBySignature[default] = ArchetypeId.Empty;
    }

    public int Count => _archetypes.Count;

    /// <summary>The root archetype (<see cref="ArchetypeId.Empty"/>) holding entities with no components.</summary>
    public Archetype Empty { get; }

    public Archetype Get(ArchetypeId id)
    {
        if ((uint)id.Value >= (uint)_archetypes.Count)
            throw new KeyNotFoundException($"Archetype id {id.Value} does not exist.");

        return _archetypes[id.Value];
    }

    /// <summary>
    /// Returns the archetype for <paramref name="signature"/>, creating it and its columns
    /// (skipping tag components) on first request.
    /// </summary>
    public Archetype GetOrCreate(ComponentSignature signature)
    {
        if (_idBySignature.TryGetValue(signature, out var id))
            return _archetypes[id.Value];

        id = new ArchetypeId(_archetypes.Count);
        var archetype = new Archetype(id, signature, BuildColumns(signature));

        _archetypes.Add(archetype);
        _idBySignature[signature] = id;

        return archetype;
    }

    /// <summary>
    /// Archetypes whose signature contains all of <paramref name="all"/>, at least one of
    /// <paramref name="any"/> (when that mask is non-empty), and none of <paramref name="none"/>.
    /// Pass <c>default</c> for masks that are unused.
    /// </summary>
    public IEnumerable<Archetype> Matching(
        ComponentSignature all,
        ComponentSignature any,
        ComponentSignature none)
    {
        var anySpecified = !any.Equals(default);

        foreach (var archetype in _archetypes)
        {
            var signature = archetype.Signature;

            if (!signature.ContainsAll(all))
                continue;

            if (anySpecified && (signature & any).Equals(default))
                continue;

            if (!(signature & none).Equals(default))
                continue;

            yield return archetype;
        }
    }

    private Dictionary<ComponentId, IComponentStorage> BuildColumns(ComponentSignature signature)
    {
        var columns = new Dictionary<ComponentId, IComponentStorage>();

        foreach (var componentId in signature.GetComponentIds())
        {
            // Null means the component has no prototype — a tag — so it gets a signature bit but no column.
            var column = _storages.Create(componentId);
            if (column is not null)
                columns[componentId] = column;
        }

        return columns;
    }
}
