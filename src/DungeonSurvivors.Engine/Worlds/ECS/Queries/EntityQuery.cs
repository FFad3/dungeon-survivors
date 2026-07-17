using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

public readonly struct EntityQuery<T> where T : struct
{
    private readonly IComponentStorage? _pool;

    internal EntityQuery(IComponentStorage? pool)
    {
        _pool = pool;
    }

    public Enumerator GetEnumerator() => new(_pool);

    public struct Enumerator
    {
        private readonly IComponentStorage? _pool;
        private int _index;
        private readonly int _count;

        internal Enumerator(IComponentStorage? pool)
        {
            _pool = pool;
            _count = pool?.Count ?? 0;
            _index = -1;
        }

        public Actor Current =>
            _pool?.EntityAt(_index)
            ?? throw new InvalidOperationException("Enumerator does not contain a component pool.");

        public bool MoveNext()
        {
            if (_pool is null)
                return false;

            var nextIndex = _index + 1;

            if (nextIndex >= _count)
                return false;

            _index = nextIndex;
            return true;
        }
    }
}

public readonly struct EntityQuery<T1, T2>
    where T1 : struct
    where T2 : struct
{
    private readonly IComponentStorage? _primary;
    private readonly IComponentStorage? _other1;

    internal EntityQuery(
        IComponentStorage? first,
        IComponentStorage? second)
    {
        if (first is null || second is null)
        {
            _primary = null;
            _other1 = null;
            return;
        }

        IComponentStorage primary = first;
        IComponentStorage other1 = second;

        MoveSmallerToPrimary(ref primary, ref other1);

        _primary = primary;
        _other1 = other1;
    }

    public Enumerator GetEnumerator() => new(_primary, _other1);

    private static void MoveSmallerToPrimary(ref IComponentStorage primary, ref IComponentStorage candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IComponentStorage? _primary;
        private readonly IComponentStorage? _other1;
        private readonly int _count;

        private int _index;

        internal Enumerator(
            IComponentStorage? primary,
            IComponentStorage? other1)
        {
            _primary = primary;
            _other1 = other1;

            _count = _primary?.Count ?? 0;

            _index = -1;
            Current = default;
        }

        public Actor Current { get; private set; }

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var entity = _primary!.EntityAt(_index);

                if (!_other1!.Has(entity))
                    continue;

                Current = entity;
                return true;
            }

            return false;
        }
    }
}

public readonly struct EntityQuery<T1, T2, T3>
    where T1 : struct
    where T2 : struct
    where T3 : struct
{
    private readonly IComponentStorage? _primary;
    private readonly IComponentStorage? _other1;
    private readonly IComponentStorage? _other2;

    internal EntityQuery(
        IComponentStorage? first,
        IComponentStorage? second,
        IComponentStorage? third)
    {
        if (first is null ||
            second is null ||
            third is null)
        {
            _primary = null;
            _other1 = null;
            _other2 = null;
            return;
        }

        IComponentStorage primary = first;
        IComponentStorage other1 = second;
        IComponentStorage other2 = third;

        MoveSmallerToPrimary(ref primary, ref other1);
        MoveSmallerToPrimary(ref primary, ref other2);

        _primary = primary;
        _other1 = other1;
        _other2 = other2;
    }

    public Enumerator GetEnumerator() => new(_primary, _other1, _other2);

    private static void MoveSmallerToPrimary(ref IComponentStorage primary, ref IComponentStorage candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IComponentStorage? _primary;
        private readonly IComponentStorage? _other1;
        private readonly IComponentStorage? _other2;
        private readonly int _count;

        private int _index;

        internal Enumerator(
            IComponentStorage? primary,
            IComponentStorage? other1,
            IComponentStorage? other2)
        {
            _primary = primary;
            _other1 = other1;
            _other2 = other2;

            _count = _primary?.Count ?? 0;

            _index = -1;
            Current = default;
        }

        public Actor Current { get; private set; }

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var entity = _primary!.EntityAt(_index);

                if (!_other1!.Has(entity))
                    continue;

                if (!_other2!.Has(entity))
                    continue;

                Current = entity;
                return true;
            }

            return false;
        }
    }
}

public readonly struct EntityQuery<T1, T2, T3, T4>
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
{
    private readonly IComponentStorage? _primary;
    private readonly IComponentStorage? _other1;
    private readonly IComponentStorage? _other2;
    private readonly IComponentStorage? _other3;

    internal EntityQuery(
        IComponentStorage? first,
        IComponentStorage? second,
        IComponentStorage? third,
        IComponentStorage? fourth)
    {
        if (first is null ||
            second is null ||
            third is null ||
            fourth is null)
        {
            _primary = null;
            _other1 = null;
            _other2 = null;
            _other3 = null;
            return;
        }

        IComponentStorage primary = first;
        IComponentStorage other1 = second;
        IComponentStorage other2 = third;
        IComponentStorage other3 = fourth;

        MoveSmallerToPrimary(ref primary, ref other1);
        MoveSmallerToPrimary(ref primary, ref other2);
        MoveSmallerToPrimary(ref primary, ref other3);

        _primary = primary;
        _other1 = other1;
        _other2 = other2;
        _other3 = other3;
    }

    public Enumerator GetEnumerator() => new(_primary, _other1, _other2, _other3);

    private static void MoveSmallerToPrimary(ref IComponentStorage primary, ref IComponentStorage candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IComponentStorage? _primary;
        private readonly IComponentStorage? _other1;
        private readonly IComponentStorage? _other2;
        private readonly IComponentStorage? _other3;

        private int _index;
        private readonly int _count;

        internal Enumerator(
            IComponentStorage? primary,
            IComponentStorage? other1,
            IComponentStorage? other2,
            IComponentStorage? other3)
        {
            _primary = primary;
            _other1 = other1;
            _other2 = other2;
            _other3 = other3;
            _count = _primary?.Count ?? 0;

            _index = -1;
            Current = default;
        }

        public Actor Current { get; private set; }

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var entity = _primary!.EntityAt(_index);

                if (!_other1!.Has(entity))
                    continue;

                if (!_other2!.Has(entity))
                    continue;

                if (!_other3!.Has(entity))
                    continue;

                Current = entity;
                return true;
            }

            return false;
        }
    }
}