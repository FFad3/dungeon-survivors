using System.Collections;
using DungeonSurvivors.Engine.Worlds.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

public readonly struct Query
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

    public void ForEach<T1, T2>(RefAction<T1, T2> action)
        where T1 : struct
        where T2 : struct
    {
        var archetypes = _context.GetMatching(_description);
        for (int i = 0; i < archetypes.Count; i++)
        {
            var archetype = archetypes[i];

            var col1 = archetype.GetColumn<T1>().AsSpan();
            var col2 = archetype.GetColumn<T2>().AsSpan();

            for (int j = 0; j < archetype.Count; j++)
                action(ref col1[j], ref col2[j]);
        }
    }

    public void ForEach<T1, T2, T3>(RefAction<T1, T2, T3> action)
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        var archetypes = _context.GetMatching(_description);
        for (int i = 0; i < archetypes.Count; i++)
        {
            var archetype = archetypes[i];

            var col1 = archetype.GetColumn<T1>().AsSpan();
            var col2 = archetype.GetColumn<T2>().AsSpan();
            var col3 = archetype.GetColumn<T3>().AsSpan();

            for (int j = 0; j < archetype.Count; j++)
                action(ref col1[j], ref col2[j], ref col3[j]);
        }
    }

    public struct Enumerator : IEnumerator<EntityRef>
    {
        private readonly QueryContext _context;
        private readonly IReadOnlyList<Archetype> _archetypes;

        private int _archetypeIndex;
        private int _row;
        private Archetype? _archetype;

        public EntityRef Current { get; private set; }

        internal Enumerator(QueryContext context, IReadOnlyList<Archetype> archetypes)
        {
            _context = context;
            _archetypes = archetypes;

            _archetypeIndex = -1;
            _row = 0;
            _archetype = null;

            Current = default;
        }

        public bool MoveNext()
        {
            while (true)
            {
                if (_archetype is not null && _row < _archetype.Count)
                {
                    Current = _context.GetReference(_archetype.Entities[_row]);
                    _row++;

                    return true;
                }

                _archetypeIndex++;

                if (_archetypeIndex >= _archetypes.Count)
                    return false;

                _archetype = _archetypes[_archetypeIndex];
                _row = 0;
            }
        }

        object IEnumerator.Current => Current;

        public void Dispose()
        {
        }

        public void Reset() => throw new NotSupportedException();
    }
}

public delegate void RefAction<T1, T2>(
    ref T1 component1,
    ref T2 component2)
    where T1 : struct
    where T2 : struct;

public delegate void RefAction<T1, T2, T3>(
    ref T1 component1,
    ref T2 component2,
    ref T3 component3)
    where T1 : struct
    where T2 : struct
    where T3 : struct;