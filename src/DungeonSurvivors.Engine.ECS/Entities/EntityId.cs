namespace DungeonSurvivors.Engine.ECS.Entities;

public readonly record struct EntityId(int Value)
{
    public EntityId Next() => new(checked(Value + 1));
    public override string ToString() => Value.ToString();
}