using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.ECS.Entities;

internal class EntityRegistry
{
    private readonly EntityIdPool _pool = new();
    private readonly List<EntityRecord> _records;
    public int Count { get; private set; }

    public EntityRegistry(int initialCapacity = 100)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);
        _records = new List<EntityRecord>(initialCapacity);
    }

    public Entity Create()
    {
        var id = _pool.Rent();
        ref var record = ref GetOrCreate(id.Value);
        record.Location = EntityLocation.Unassigned;
        record.IsAlive = true;

        Count++;

        return new Entity(id, record.Generation);
    }

    public bool Destroy(Entity entity)
    {
        var index = entity.Id.Value;

        if (index < 0 || index >= _records.Count)
            return false;

        ref var record = ref GetRecord(index);

        if (!record.IsAlive || record.Generation != entity.Generation)
            return false;

        record.Deactivate();

        _pool.Return(entity.Id);

        return true;
    }

    public bool IsAlive(Entity entity)
    {
        var index = entity.Id.Value;

        if (index < 0 || index >= _records.Count)
            return false;

        ref var record = ref GetRecord(index);

        return record.IsAlive && record.Generation == entity.Generation;
    }

    public EntityLocation GetLocation(Entity entity)
    {
        if (!IsAlive(entity))
            throw new InvalidOperationException($"Entity {entity} is not alive.");

        return GetRecord(entity.Id.Value).Location;
    }

    public void SetLocation(Entity entity, EntityLocation location)
    {
        if (location == EntityLocation.Unassigned)
            throw new ArgumentException("Location must not be unassigned.", nameof(location));

        if (!IsAlive(entity))
            throw new InvalidOperationException($"Entity {entity} is not alive.");

        ref var record = ref GetRecord(entity.Id.Value);
        record.Location = location;
    }

    private ref EntityRecord GetOrCreate(int index)
    {
        if (index == _records.Count)
            _records.Add(default);

        return ref GetRecord(index);
    }

    private ref EntityRecord GetRecord(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _records.Count);
        return ref CollectionsMarshal.AsSpan(_records)[index];
    }
}