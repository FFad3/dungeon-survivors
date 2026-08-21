using DungeonSurvivors.Engine.Utils;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds.ECS.Archetypes;

internal sealed class Archetype
{
    private readonly DenseArray<Entity> _entities;
    private readonly Dictionary<ComponentId, IComponentColumn> _columnsById = new();
    private readonly Dictionary<Type, IComponentColumn> _columnsByType = new();

    public Archetype(
        ComponentSignature componentSignature,
        IEnumerable<IComponentColumn> columns,
        int initialCapacity = 16)
    {
        ComponentSignature = componentSignature;
        foreach (var column in columns)
        {
            _columnsById.Add(column.ComponentId, column);
            _columnsByType.Add(column.ComponentType, column);
        }

        _entities = new DenseArray<Entity>(initialCapacity);
    }

    internal ReadOnlySpan<Entity> Entities => _entities.AsSpan();
    public ComponentSignature ComponentSignature { get; }
    public int Count => _entities.Count;

    public int Add(Entity entity)
    {
        var index = _entities.Add(entity);

        foreach (var componentStorage in _columnsById.Values)
            componentStorage.Add();

        return index;
    }

    public Entity? RemoveSwapBack(int index)
    {
        if ((uint)index >= (uint)_entities.Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        var lastIndex = _entities.Count - 1;
        Entity? moved = null;

        if (index != lastIndex)
            moved = _entities[lastIndex];

        _entities.RemoveSwapBack(index);

        foreach (var componentStorage in _columnsById.Values)
            componentStorage.RemoveSwapBack(index);

        return moved;
    }

    public ref T GetComponent<T>(ComponentId componentId, int row) where T : struct =>
        ref GetColumn<T>(componentId).Get(row);

    public ref T GetComponent<T>(int row) where T : struct =>
        ref GetColumn<T>().Get(row);

    public void CopyRowTo(int sourceRow, Archetype dest, int destRow)
    {
        foreach (var (componentId, sourceColumn) in _columnsById)
        {
            if (!dest._columnsById.TryGetValue(componentId, out var destinationColumn))
                continue;

            sourceColumn.CopyTo(sourceRow, destinationColumn, destRow);
        }
    }

    internal IComponentColumn<T> GetColumn<T>(ComponentId componentId) where T : struct
    {
        if (_columnsById.TryGetValue(componentId, out var value))
            return (IComponentColumn<T>)value;

        throw new KeyNotFoundException();
    }

    internal IComponentColumn<T> GetColumn<T>() where T : struct
    {
        if (_columnsByType.TryGetValue(typeof(T), out var value))
            return (IComponentColumn<T>)value;

        throw new KeyNotFoundException();
    }

    public bool Has(ComponentId componentId) => ComponentSignature.Contains(componentId);
    public bool Has<T>() => _columnsByType.ContainsKey(typeof(T));
}