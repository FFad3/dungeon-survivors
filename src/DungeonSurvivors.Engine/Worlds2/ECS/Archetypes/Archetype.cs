using DungeonSurvivors.Engine.Utils;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Entities;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

internal sealed class Archetype
{
    private readonly DenseArray<EntityId> _entities;
    private readonly Dictionary<ComponentId, IComponentColumn> _columns;

    public Archetype(
        ComponentSignature componentSignature,
        Dictionary<ComponentId, IComponentColumn> columns,
        int initialCapacity = 16)
    {
        ComponentSignature = componentSignature;
        _columns = columns;
        _entities = new DenseArray<EntityId>(initialCapacity);
    }

    internal ReadOnlySpan<EntityId> Entities => _entities.AsSpan();
    public ComponentSignature ComponentSignature { get; }
    public int Count => _entities.Count;

    public int Add(EntityId entityId)
    {
        var index = _entities.Add(entityId);

        foreach (var componentStorage in _columns.Values)
            componentStorage.Add();

        return index;
    }

    public EntityId? RemoveSwapBack(int index)
    {
        if ((uint)index >= (uint)_entities.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        var lastIndex = _entities.Count - 1;
        EntityId? moved = null;

        if (index != lastIndex)
            moved = _entities[lastIndex];

        _entities.RemoveSwapBack(index);

        foreach (var componentStorage in _columns.Values)
            componentStorage.RemoveSwapBack(index);

        return moved;
    }

    public ref T GetComponent<T>(ComponentId componentId, int row) where T : struct =>
        ref GetColumn<T>(componentId).Get(row);

    public void CopyRowTo(int sourceRow, Archetype dest, int destRow)
    {
        foreach (var (componentId, sourceColumn) in _columns)
        {
            if (!dest._columns.TryGetValue(componentId, out var destinationColumn))
                continue;

            sourceColumn.CopyTo(sourceRow, destinationColumn, destRow);
        }
    }

    private IComponentColumn<T> GetColumn<T>(ComponentId componentId) where T : struct
    {
        if (_columns.TryGetValue(componentId, out var value))
            return (IComponentColumn<T>)value;

        throw new KeyNotFoundException();
    }

    internal EntityId GetEntityId(int row) => _entities[row];

    public bool Has(ComponentId componentId) => ComponentSignature.Contains(componentId);
}