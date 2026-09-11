using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS.Archetypes;

namespace DungeonSurvivors.Engine.ECS.Queries;

internal class QueryCache
{
    private readonly ArchetypeRegistry _archetypes;
    private readonly Dictionary<QuerySignature, QueryCacheEntry> _cache = new();
    public QueryCache(ArchetypeRegistry archetypes)
    {
        _archetypes = archetypes;
    }

    public ReadOnlySpan<Archetype> GetMatching(QuerySignature query)
    {
        if (!_cache.TryGetValue(query, out var entry))
        {
            entry = new QueryCacheEntry();
            _cache.Add(query, entry);
        }

        var archetypes = _archetypes.AsReadOnlySpan();

        int i = entry.CheckedArchetypeCount;

        while (i < archetypes.Length)
        {
            var archetype = archetypes[i];
            if (query.Matches(archetype.Signature))
                entry.Archetypes.Add(archetype);
            i++;

            entry.CheckedArchetypeCount = i;
        }

        return CollectionsMarshal.AsSpan(entry.Archetypes);
    }

    private sealed class QueryCacheEntry
    {
        public List<Archetype> Archetypes { get; } = new();
        public int CheckedArchetypeCount;
    }
}