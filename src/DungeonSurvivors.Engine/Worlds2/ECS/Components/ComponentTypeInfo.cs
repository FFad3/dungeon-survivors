namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

internal readonly record struct ComponentTypeInfo(
    ComponentTypeId Id,
    Type Type,
    ComponentTypeKey Key,
    ComponentUsage Usage
);

internal readonly record struct ComponentTypeId(int Value);

internal readonly record struct ComponentTypeKey
{
    public ComponentTypeKey(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        Value = value;
    }

    public string Value { get; }

    public override string ToString() => Value;
}