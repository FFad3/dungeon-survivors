namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

/// <summary>
/// Defines a component and its usage.
/// </summary>
[AttributeUsage(AttributeTargets.Struct)]
public sealed class ComponentAttribute : Attribute
{
    public ComponentAttribute(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        Key = key;
    }

    public string Key { get; }
}