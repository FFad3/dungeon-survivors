using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Queries;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

internal sealed class ArchetypeRegistry(ComponentRegistry components)
{
    private readonly ArchetypeQueryCache _queries = new();
    private readonly ArchetypeStore _store = new();
    public Archetype Empty => Get(ComponentSignature.Empty);
    public IEnumerable<Archetype> All => _store.All;

    public Archetype Get(ComponentSignature signature)
    {
        if (_store.TryGet(signature, out var archetype))
            return archetype;

        archetype = Create(signature);
        _store.Add(archetype);

        return archetype;
    }

    private Archetype Create(ComponentSignature signature)
    {
        var columns = new Dictionary<ComponentId, IComponentColumn>();

        foreach (var componentId in signature)
        {
            columns.Add(componentId, components.CreateColumn(componentId));
        }

        var archetype = new Archetype(signature, columns);
        _queries.Add(archetype);
        return archetype;
    }
    
    public IReadOnlyList<Archetype> GetMatching(
        in QueryDescription description)
    {
        return _queries.GetMatching( description, _store.All);
    }
}