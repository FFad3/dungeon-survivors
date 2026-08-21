using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

internal sealed class EntityRegistry
{
    private readonly Stack<EntityId> _freeIds = new();
    private readonly List<EntityRecord> _entries = new();

    public int Count { get; private set; }

    public Entity Create()
    {
        if (_freeIds.TryPop(out var id))
        {
            ref var entry = ref EntryFor(id);

            entry.Activate();

            Count++;
            return new Entity(id, entry.Generation);
        }

        id = EntityId.From(_entries.Count);
        _entries.Add(EntityRecord.New());

        Count++;
        return Entity.New(id);
    }

    public bool Destroy(Entity entity)
    {
        if (!TryGetEntry(entity, out var id))
            return false;

        ref var entry = ref EntryFor(id);
        entry.Deactivate();

        _freeIds.Push(id);
        Count--;

        return true;
    }

    public Entity Get(EntityId entityId)
    {
        if ((uint)entityId.Value >= (uint)_entries.Count)
            throw new ArgumentOutOfRangeException(nameof(entityId));

        var entry = _entries[entityId.Value];
        var entity = new Entity(entityId, entry.Generation);
        EnsureAlive(entity);

        return entity;
    }

    public bool IsAlive(Entity entity)
        => TryGetEntry(entity, out _);

    public EntityLocation GetLocation(Entity entity)
    {
        if (TryGetLocation(entity, out var location))
            return location;

        throw new InvalidOperationException($"{entity} is not alive.");
    }

    public bool TryGetLocation(Entity entity, out EntityLocation location)
    {
        var id = entity.Id.Value;

        if ((uint)id >= (uint)_entries.Count)
        {
            location = default;
            return false;
        }

        var entry = CollectionsMarshal.AsSpan(_entries)[id];

        if (!entry.IsAlive || entry.Generation != entity.Generation)
        {
            location = default;
            return false;
        }

        location = entry.Location;
        return true;
    }

    public void SetLocation(EntityId entityId, EntityLocation location) => EntryFor(entityId).Location = location;

    public IEnumerable<Entity> EnumerateAlive()
    {
        for (var i = 0; i < _entries.Count; i++)
        {
            var entry = _entries[i];
            var id = EntityId.From(i);
            if (entry.IsAlive)
                yield return new Entity(id, entry.Generation);
        }
    }

    private bool TryGetEntry(Entity entity, out EntityId id)
    {
        id = entity.Id;

        if ((uint)id.Value >= (uint)_entries.Count)
            return false;

        var entry = _entries[id.Value];
        return entry.IsAlive && entry.Generation == entity.Generation;
    }

    private void EnsureAlive(Entity entity)
    {
        if (!IsAlive(entity))
            throw new InvalidOperationException($"{entity} is not alive.");
    }

    private ref EntityRecord EntryFor(Entity entity) => ref EntryFor(entity.Id);
    private ref EntityRecord EntryFor(EntityId id) => ref EntryAt(id.Value);
    private ref EntityRecord EntryAt(int id) => ref CollectionsMarshal.AsSpan(_entries)[id];

    private struct EntityRecord
    {
        public int Generation;
        public bool IsAlive;
        public EntityLocation Location;

        public static EntityRecord New() => new()
        {
            Generation = 0,
            IsAlive = true,
            Location = EntityLocation.Unassigned
        };

        public void Activate()
        {
            IsAlive = true;
            Location = EntityLocation.Unassigned;
        }

        public void Deactivate()
        {
            IsAlive = false;
            Generation++;
            Location = EntityLocation.Unassigned;
        }
    }
}
