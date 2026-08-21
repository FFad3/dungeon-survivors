using DungeonSurvivors.Engine.Worlds.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

/// <summary>Assigns compact runtime ids to component types.</summary>
internal sealed class ComponentRegistry
{
    private readonly List<ComponentDescriptor> _descriptors = new();
    private readonly Dictionary<Type, ComponentId> _idsByType = new();
    public int Count => _descriptors.Count;

    public ComponentId GetId<T>() where T : struct
    {
        var type = typeof(T);

        if (_idsByType.TryGetValue(type, out var id))
            return id;

        id = new ComponentId(_idsByType.Count);

        var descriptor = new ComponentDescriptor(
            id,
            type,
            static (id) => new ComponentColumn<T>(id));

        _descriptors.Add(descriptor);
        _idsByType.Add(type, id);

        return id;
    }

    public IComponentColumn CreateColumn(ComponentId componentId)
        => _descriptors[componentId.Value].CreateColumn();
}