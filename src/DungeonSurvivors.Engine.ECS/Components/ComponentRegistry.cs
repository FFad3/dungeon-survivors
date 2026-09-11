using System.Reflection;

namespace DungeonSurvivors.Engine.ECS.Components;

internal class ComponentRegistry
{
    private readonly Dictionary<Type, ComponentId> _componentIdByType = new();
    private readonly Dictionary<ComponentId, Func<IComponentStorage>> _factoriesById = new();

    private static readonly MethodInfo GetIdMethod =
        typeof(ComponentRegistry).GetMethod(
            nameof(GetId),
            genericParameterCount: 1,
            types: Type.EmptyTypes)
        ?? throw new InvalidOperationException(
            "Generic GetId method was not found.");

    public ComponentId GetId<T>() where T : struct, IComponent
    {
        var type = typeof(T);

        if (_componentIdByType.TryGetValue(type, out var id))
            return id;

        id = new ComponentId(_componentIdByType.Count);
        _componentIdByType.Add(type, id);
        _factoriesById.Add(id, () => new ComponentStorage<T>(id));

        return id;
    }

    public ComponentId GetId(Type type)
    {
        if (_componentIdByType.TryGetValue(type, out var id))
            return id;

        return (ComponentId)GetIdMethod
            .MakeGenericMethod(type)
            .Invoke(this, null)!;
    }

    public IComponentStorage CreateColumn(ComponentId componentId)
        => _factoriesById[componentId]();
}