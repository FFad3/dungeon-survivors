namespace DungeonSurvivors.Engine.ECS.Entities;

public readonly record struct Generation(uint Value)
{
    public static Generation Max { get; } = new(uint.MaxValue);
    public Generation Next() => new(checked(Value + 1));
    public override string ToString() => Value.ToString();
}