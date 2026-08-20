using DungeonSurvivors.Engine.Worlds2.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

internal sealed class ArchetypeQueryCache
{
    private readonly Dictionary<QueryDescription, List<Archetype>> _cache = new();

    public IReadOnlyList<Archetype> GetMatching(in QueryDescription description, IEnumerable<Archetype> archetypes)
    {
        if (_cache.TryGetValue(description, out var cached))
            return cached;

        var matching = new List<Archetype>();

        foreach (var archetype in archetypes)
        {
            if (description.Matches(archetype.ComponentSignature))
                matching.Add(archetype);
        }

        _cache.Add(description, matching);

        return matching;
    }

    public void Add(Archetype archetype)
    {
        foreach (var (description, matching) in _cache)
        {
            if (description.Matches(archetype.ComponentSignature))
                matching.Add(archetype);
        }
    }
}