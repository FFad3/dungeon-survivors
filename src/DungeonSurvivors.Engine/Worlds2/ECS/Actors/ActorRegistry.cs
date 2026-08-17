using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Actors;

internal interface IActorRegistry
{
    int Count { get; }
    Actor Create();
    bool IsAlive(Actor actor);
    bool Destroy(Actor actor);
    ActorLocation GetLocation(Actor actor);
    void SetLocation(Actor actor, ActorLocation newLocation);
    IEnumerable<Actor> EnumerateAlive();
}

internal sealed class ActorRegistry : IActorRegistry
{
    private readonly Stack<int> _freeIds = new();
    private readonly List<Entry> _entries = new();

    public int Count { get; private set; }

    public Actor Create()
    {
        if (_freeIds.TryPop(out var id))
        {
            ref var entry = ref EntryAt(id);
            entry.Activate();

            Count++;
            return new Actor(id, entry.Generation);
        }

        id = _entries.Count;

        _entries.Add(Entry.Create());

        Count++;
        return new Actor(id, 0);
    }

    public bool Destroy(Actor actor)
    {
        if (!TryGetEntry(actor, out var id))
            return false;

        ref var entry = ref EntryAt(id);
        entry.Deactivate();

        _freeIds.Push(id);
        Count--;

        return true;
    }

    public bool IsAlive(Actor actor)
        => TryGetEntry(actor, out _);

    public ActorLocation GetLocation(Actor actor)
    {
        EnsureAlive(actor);
        return EntryAt(actor.Id).Location;
    }

    public void SetLocation(Actor actor, ActorLocation location)
    {
        EnsureAlive(actor);
        EntryAt(actor.Id).Location = location;
    }

    public IEnumerable<Actor> EnumerateAlive()
    {
        for (var id = 0; id < _entries.Count; id++)
        {
            var entry = _entries[id];

            if (entry.Alive)
                yield return new Actor(id, entry.Generation);
        }
    }

    private bool TryGetEntry(Actor actor, out int id)
    {
        id = actor.Id;

        if ((uint)id >= (uint)_entries.Count)
            return false;

        var entry = _entries[id];

        return entry.Alive &&
               entry.Generation == actor.Generation;
    }

    private void EnsureAlive(Actor actor)
    {
        if (!IsAlive(actor))
            throw new InvalidOperationException($"{actor} is not alive.");
    }

    private ref Entry EntryAt(int id)
        => ref CollectionsMarshal.AsSpan(_entries)[id];

    private struct Entry
    {
        public int Generation;
        public bool Alive;
        public ActorLocation Location;

        public static Entry Create() => new()
        {
            Generation = 0,
            Alive = true,
            Location = ActorLocation.Unassigned
        };

        public void Activate()
        {
            Alive = true;
            Location = ActorLocation.Unassigned;
        }

        public void Deactivate()
        {
            Alive = false;
            Generation++;
            Location = ActorLocation.Unassigned;
        }
    }
}