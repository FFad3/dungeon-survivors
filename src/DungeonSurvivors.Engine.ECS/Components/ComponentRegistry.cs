using DungeonSurvivors.Engine.ECS.Archetypes;

namespace DungeonSurvivors.Engine.ECS.Components;

internal class ComponentRegistry
{
    private readonly Dictionary<Type, ComponentId> _componentIdByType = new();
    private readonly Dictionary<ComponentId, Func<IArchetypeColumn>> _factoriesById = new();

    //TODO: Add Create ComponentColumn 

    public ComponentId GetId<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (_componentIdByType.TryGetValue(type, out var id))
            return id;

        id = new ComponentId(_componentIdByType.Count);
        _componentIdByType.Add(type, id);
        _factoriesById.Add(id, () => new ArchetypeColumn<T>(id));

        return id;
    }

    public IArchetypeColumn CreateColumn(ComponentId componentId)
        => _factoriesById[componentId]();
}