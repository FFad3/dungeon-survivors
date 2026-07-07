namespace DungeonSurvivors.Engine.ECS.Entities;

public readonly record struct Entity(int Id, int Generation)
{
    public override string ToString() => $"Entity({Id}:{Generation})";
    public static Entity None { get; } = new(int.MinValue, int.MinValue);
}