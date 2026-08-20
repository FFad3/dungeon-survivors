using System.Collections;
using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds2.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Queries;

public readonly struct Query : IEnumerable<EntityRef>
{
    private readonly QueryContext _context;
    private readonly QueryDescription _description;

    internal Query(QueryContext context, QueryDescription description)
    {
        _description = description;
        _context = context;
    }

    public Query With<T>() where T : struct
    {
        var id = _context.GetComponentId<T>();

        return new Query(
            _context,
            _description.With(id)
        );
    }

    public Query Without<T>() where T : struct
    {
        var id = _context.GetComponentId<T>();

        return new Query(
            _context,
            _description.Without(id));
    }

    public Query WithAny<T>() where T : struct
    {
        var id = _context.GetComponentId<T>();

        return new Query(
            _context,
            _description.WithAny(id));
    }

    public Enumerator GetEnumerator()
    {
        var archetypes = _context.GetMatching(_description);

        return new Enumerator(_context, archetypes);
    }

    IEnumerator<EntityRef> IEnumerable<EntityRef>.GetEnumerator() => GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public struct Enumerator : IEnumerator<EntityRef>
    {
        private readonly QueryContext _context;
        private readonly IReadOnlyList<Archetype> _archetypes;

        private int _archetypeIndex;
        private int _row;

        public EntityRef Current { get; private set; }

        internal Enumerator(QueryContext context, IReadOnlyList<Archetype> archetypes)
        {
            _context = context;
            _archetypes = archetypes;

            _archetypeIndex = 0;
            _row = -1;

            Current = default;
        }

        public bool MoveNext()
        {
            while (_archetypeIndex < _archetypes.Count)
            {
                var archetype = _archetypes[_archetypeIndex];

                _row++;

                if (_row < archetype.Count)
                {
                    Current = _context.GetReference(archetype.GetEntityId(_row));

                    return true;
                }

                _archetypeIndex++;
                _row = -1;
            }

            return false;
        }

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }

        public void Reset() => throw new NotSupportedException();
    }
}