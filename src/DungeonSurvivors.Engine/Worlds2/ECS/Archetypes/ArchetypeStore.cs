using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

internal sealed class ArchetypeStore
{
    private readonly Dictionary<ComponentSignature, Archetype> _archetypes = new();
    public int Count => _archetypes.Count;
    public IEnumerable<Archetype> All => _archetypes.Values;

    public bool TryGet(ComponentSignature signature, out Archetype archetype)
    {
        return _archetypes.TryGetValue(signature, out archetype!);
    }

    public void Add(Archetype archetype)
    {
        _archetypes.Add(archetype.ComponentSignature, archetype);
    }
}