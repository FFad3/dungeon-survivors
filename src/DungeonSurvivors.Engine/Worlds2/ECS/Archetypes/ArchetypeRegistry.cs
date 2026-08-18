using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

/// <summary>
/// Owns every archetype, keyed by its component mask (<see cref="ComponentSignature"/>) — the
/// signature is the archetype's identity. Creates archetypes and their columns lazily on first use
/// and answers query matching. The empty archetype always exists as the initial location for
/// freshly created entities.
/// </summary>
internal sealed class ArchetypeRegistry
{
    private readonly ComponentStorageRegistry _storages;
    private readonly Dictionary<ComponentSignature, Archetype> _bySignature = new();

    public ArchetypeRegistry(ComponentStorageRegistry storages)
    {
        _storages = storages;

        Empty = new Archetype(default, new Dictionary<Type, IComponentStorage>());
        _bySignature[default] = Empty;
    }

    public int Count => _bySignature.Count;

    /// <summary>The root archetype holding entities with no components.</summary>
    public Archetype Empty { get; }

    /// <summary>
    /// Returns the archetype for <paramref name="signature"/>, creating it and its columns
    /// (skipping tag components) on first request.
    /// </summary>
    public Archetype GetOrCreate(ComponentSignature signature)
    {
        if (_bySignature.TryGetValue(signature, out var archetype))
            return archetype;

        archetype = new Archetype(signature, BuildColumns(signature));
        _bySignature[signature] = archetype;

        return archetype;
    }

    /// <summary>
    /// Archetypes whose signature contains all of <paramref name="all"/>, at least one of
    /// <paramref name="any"/> (when non-empty), and none of <paramref name="none"/>.
    /// </summary>
    public IEnumerable<Archetype> Matching(
        ComponentSignature all,
        ComponentSignature any,
        ComponentSignature none)
    {
        var anySpecified = !any.Equals(default);

        foreach (var archetype in _bySignature.Values)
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

    private Dictionary<Type, IComponentStorage> BuildColumns(ComponentSignature signature)
    {
        var columns = new Dictionary<Type, IComponentStorage>();

        foreach (var componentId in signature.GetComponentIds())
        {
            // Null means the component has no prototype — a tag — so it gets a signature bit but no column.
            var column = _storages.Create(componentId);
            if (column is not null)
                columns[column.ComponentType] = column;
        }

        return columns;
    }
}
