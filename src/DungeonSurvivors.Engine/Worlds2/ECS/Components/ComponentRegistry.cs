using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

internal interface IComponentRegistry
{
    void Register<T>() where T : struct;
    ComponentId GetId<T>() where T : struct;
    IComponentColumn CreateColumn(ComponentId componentId);
}

/// <summary>Assigns compact runtime ids to component types.</summary>
internal sealed class ComponentRegistry
{
    private readonly List<ComponentDescriptor> _descriptors = new();
    private readonly Dictionary<Type, ComponentId> _idsByType = new();
    public int Count => _descriptors.Count;

    public void Register<T>() where T : struct
    {
        var type = typeof(T);

        if (_idsByType.ContainsKey(type))
            return;

        var id = new ComponentId(_idsByType.Count);

        var descriptor = new ComponentDescriptor(
            id,
            type,
            static () => new ComponentColumn<T>());

        _descriptors.Add(descriptor);
        _idsByType.Add(type, id);
    }

    public ComponentId GetId<T>() where T : struct
    {
        if (_idsByType.TryGetValue(typeof(T), out var id))
            return id;

        throw new InvalidOperationException(
            $"Component '{typeof(T).Name}' is not registered.");
    }

    public IComponentColumn CreateColumn(ComponentId componentId)
        => _descriptors[componentId.Value].CreateColumn();
}