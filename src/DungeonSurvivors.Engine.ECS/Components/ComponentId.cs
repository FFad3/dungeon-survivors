namespace DungeonSurvivors.Engine.ECS.Components;

public readonly record struct ComponentId(int Value)
{
    public override string ToString() => Value.ToString();
}