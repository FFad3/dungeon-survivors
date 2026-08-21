using DungeonSurvivors.Engine.Worlds.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal sealed class ComponentDescriptor
{
    private readonly Func<ComponentId, IComponentColumn> _columnFactory;

    public ComponentId Id { get; }
    public Type ComponentType { get; }

    public ComponentDescriptor(ComponentId id, Type componentType, Func<ComponentId, IComponentColumn> columnFactory)
    {
        Id = id;
        ComponentType = componentType;
        _columnFactory = columnFactory;
    }

    public IComponentColumn CreateColumn() => _columnFactory(Id);
}

internal readonly record struct ComponentId(int Value);

internal readonly record struct SerializationKey
{
    public SerializationKey(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;
}