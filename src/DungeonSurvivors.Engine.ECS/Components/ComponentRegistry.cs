namespace DungeonSurvivors.Engine.ECS.Components;

internal class ComponentRegistry
{
    private readonly Dictionary<Type, ComponentId> _componentIdByType = new();

    //TODO: Add Create ComponentColumn 

    public ComponentId GetComponentId<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (_componentIdByType.TryGetValue(type, out var id))
            return id;

        id = new ComponentId(_componentIdByType.Count);
        _componentIdByType.Add(type, id);

        return id;
    }
}