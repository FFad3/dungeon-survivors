using DungeonSurvivors.Engine.ECS.Collections;
using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Archetypes;

internal class Archetype
{
    public ArchetypeId Id { get; }
    public ComponentSignature Signature { get; }
    private readonly DenseArray<Entity> _entities = new();
    private readonly IComponentStorage[] _columns;
    private readonly Dictionary<ComponentId, IComponentStorage> _columnsByComponentId;

    public Archetype(ArchetypeId id, ComponentSignature signature, IEnumerable<IComponentStorage> columns)
    {
        Id = id;
        Signature = signature;
        _columns = columns.ToArray();
        _columnsByComponentId = _columns.ToDictionary(x => x.ComponentId, x => x);
    }

    internal IComponentStorage GetComponents(ComponentId componentId) => _columnsByComponentId[componentId];

    internal ComponentStorage<T> GetComponents<T>(ComponentId componentId) where T : struct, IComponent
        => (ComponentStorage<T>)_columnsByComponentId[componentId];

    public int Add(Entity entity)
    {
        var row = _entities.Count;
        _entities.Add(entity);
        for (int i = 0; i < _columns.Length; i++)
            _columns[i].AddDefault();
        return row;
    }

    public bool Erase(int row, out Entity movedEntity)
    {
        var moved = _entities.Erase(row, out movedEntity);

        for (int i = 0; i < _columns.Length; i++)
            _columns[i].Erase(row);

        return moved;
    }

    public bool Has(ComponentId componentId) => Signature.Contains(componentId);

    public void CopyRowTo(int sourceRow, Archetype destination, int destinationRow)
    {
        foreach (var componentId in Signature)
        {
            if (!destination.Has(componentId))
                continue;

            var sourceColumn = GetComponents(componentId);
            var destinationColumn = destination.GetComponents(componentId);
            sourceColumn.CopyTo(sourceRow, destinationColumn, destinationRow);
        }
    }

    public ReadOnlySpan<Entity> EntitiesAsSpan() => _entities.AsSpan();
}