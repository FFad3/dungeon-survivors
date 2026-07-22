using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

public readonly struct ActorQuery<T> where T : struct
{
    private readonly IEcsWorld _ecs;
    private readonly IComponentPool _pool;

    internal ActorQuery(
        IEcsWorld ecs,
        IComponentPool pool)
    {
        _ecs = ecs;
        _pool = pool;
    }

    public Enumerator GetEnumerator() => new(_ecs, _pool);

    public struct Enumerator
    {
        private readonly IEcsWorld _ecs;
        private readonly IComponentPool _pool;
        private readonly int _count;

        private int _index;

        internal Enumerator(IEcsWorld ecs, IComponentPool pool)
        {
            _ecs = ecs;
            _pool = pool;
            _count = pool?.Count ?? 0;
            _index = -1;
        }

        public ActorView Current =>
            ((uint)_index >= (uint)_count)
                ? throw new InvalidOperationException("Enumerator does not contain a component pool.")
                : new ActorView(_pool.Actors[_index], _ecs);

        public bool MoveNext()
        {
            var nextIndex = _index + 1;

            if (nextIndex >= _count)
                return false;

            _index = nextIndex;
            return true;
        }
    }
}

public readonly struct ActorQuery<T1, T2>
    where T1 : struct
    where T2 : struct
{
    private readonly IEcsWorld _ecs;
    private readonly IComponentPool _primary;
    private readonly IComponentPool _other1;

    internal ActorQuery(
        IEcsWorld ecs,
        IComponentPool first,
        IComponentPool second)
    {
        _ecs = ecs;
        _primary = first;
        _other1 = second;

        MoveSmallerToPrimary(ref _primary, ref _other1);
    }

    public Enumerator GetEnumerator() => new(_ecs, _primary, _other1);

    private static void MoveSmallerToPrimary(ref IComponentPool primary, ref IComponentPool candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IEcsWorld _ecs;
        private readonly IComponentPool _primary;
        private readonly IComponentPool _other1;
        private readonly int _count;

        private int _index;
        private Actor _current;

        internal Enumerator(
            IEcsWorld ecs,
            IComponentPool primary,
            IComponentPool other1)
        {
            _ecs = ecs;
            _primary = primary;
            _other1 = other1;
            _count = _primary.Count;
            _index = -1;
            _current = default;
        }

        public ActorView Current => _index < 0
            ? throw new InvalidOperationException("Enumerator is not positioned on an actor.")
            : new ActorView(_current, _ecs);

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var actor = _primary.Actors[_index];

                if (!_other1.Has(actor))
                    continue;

                _current = actor;
                return true;
            }

            return false;
        }
    }
}

public readonly struct ActorQuery<T1, T2, T3>
    where T1 : struct
    where T2 : struct
    where T3 : struct
{
    private readonly IEcsWorld _ecs;
    private readonly IComponentPool _primary;
    private readonly IComponentPool _other1;
    private readonly IComponentPool _other2;

    internal ActorQuery(
        IEcsWorld ecs,
        IComponentPool first,
        IComponentPool second,
        IComponentPool third)
    {
        _ecs = ecs;

        _primary = first;
        _other1 = second;
        _other2 = third;

        MoveSmallerToPrimary(ref _primary, ref _other1);
        MoveSmallerToPrimary(ref _primary, ref _other2);
    }

    public Enumerator GetEnumerator() => new(_ecs, _primary, _other1, _other2);

    private static void MoveSmallerToPrimary(ref IComponentPool primary, ref IComponentPool candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IEcsWorld _ecs;
        private readonly IComponentPool _primary;
        private readonly IComponentPool _other1;
        private readonly IComponentPool _other2;
        private readonly int _count;

        private int _index;
        private Actor _current;

        internal Enumerator(
            IEcsWorld ecs,
            IComponentPool primary,
            IComponentPool other1,
            IComponentPool other2)
        {
            _ecs = ecs;
            _primary = primary;
            _other1 = other1;
            _other2 = other2;

            _count = _primary.Count;
            _index = -1;
            _current = default;
        }

        public ActorView Current => _index < 0
            ? throw new InvalidOperationException("Enumerator is not positioned on an actor.")
            : new ActorView(_current, _ecs);

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var actor = _primary!.Actors[_index];

                if (!_other1!.Has(actor))
                    continue;

                if (!_other2!.Has(actor))
                    continue;

                _current = actor;
                return true;
            }

            return false;
        }
    }
}

public readonly struct ActorQuery<T1, T2, T3, T4>
    where T1 : struct
    where T2 : struct
    where T3 : struct
    where T4 : struct
{
    private readonly IEcsWorld _ecs;
    private readonly IComponentPool _primary;
    private readonly IComponentPool _other1;
    private readonly IComponentPool _other2;
    private readonly IComponentPool _other3;

    internal ActorQuery(
        IEcsWorld ecs,
        IComponentPool first,
        IComponentPool second,
        IComponentPool third,
        IComponentPool fourth)
    {
        _ecs = ecs;
        _primary = first;
        _other1 = second;
        _other2 = third;
        _other3 = fourth;

        MoveSmallerToPrimary(ref _primary, ref _other1);
        MoveSmallerToPrimary(ref _primary, ref _other2);
        MoveSmallerToPrimary(ref _primary, ref _other3);
    }

    public Enumerator GetEnumerator() => new(_ecs, _primary, _other1, _other2, _other3);

    private static void MoveSmallerToPrimary(ref IComponentPool primary, ref IComponentPool candidate)
    {
        if (candidate.Count >= primary.Count)
            return;

        (primary, candidate) = (candidate, primary);
    }

    public struct Enumerator
    {
        private readonly IEcsWorld _ecs;
        private readonly IComponentPool _primary;
        private readonly IComponentPool _other1;
        private readonly IComponentPool _other2;
        private readonly IComponentPool _other3;
        private readonly int _count;

        private int _index;
        private Actor _current;

        internal Enumerator(
            IEcsWorld ecs,
            IComponentPool primary,
            IComponentPool other1,
            IComponentPool other2,
            IComponentPool other3)
        {
            _ecs = ecs;
            _primary = primary;
            _other1 = other1;
            _other2 = other2;
            _other3 = other3;

            _count = primary.Count;
            _index = -1;
            _current = default;
        }

        public ActorView Current => _index < 0
            ? throw new InvalidOperationException("Enumerator is not positioned on an actor.")
            : new ActorView(_current, _ecs);

        public bool MoveNext()
        {
            while (++_index < _count)
            {
                var actor = _primary!.Actors[_index];

                if (!_other1!.Has(actor))
                    continue;

                if (!_other2!.Has(actor))
                    continue;

                if (!_other3!.Has(actor))
                    continue;

                _current = actor;
                return true;
            }

            return false;
        }
    }
}