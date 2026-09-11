using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Archetypes;

internal class ArchetypeRegistry
{
    private readonly ComponentRegistry _components;
    private readonly Dictionary<ComponentSignature, Archetype> _archetypesBySignature = new();
    private readonly List<Archetype> _archetypes;
    public Archetype Empty => _archetypes[0];
    public int Count => _archetypes.Count;

    public ArchetypeRegistry(ComponentRegistry components)
    {
        _components = components;

        var empty = new Archetype(
            new ArchetypeId(0),
            ComponentSignature.Empty,
            []
        );
        _archetypes = [empty];
        _archetypesBySignature.Add(empty.Signature, empty);
    }

    public Archetype Get(ArchetypeId id) => _archetypes[id.Value];

    public Archetype GetOrCreate(ComponentSignature signature)
    {
        if (_archetypesBySignature.TryGetValue(signature, out var archetype))
            return archetype;

        var columns = new List<IComponentStorage>();
        foreach (var componentId in signature)
            columns.Add(_components.CreateColumn(componentId));

        var id = new ArchetypeId(_archetypes.Count);
        archetype = new Archetype(id, signature, columns);

        _archetypes.Add(archetype);
        _archetypesBySignature.Add(signature, archetype);

        return archetype;
    }
    
    internal ReadOnlySpan<Archetype> AsReadOnlySpan()
        => CollectionsMarshal.AsSpan(_archetypes);
}