using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Tests;

[Component("test.position")]
internal struct Position
{
    public float X;
    public float Y;
}

[Component("test.velocity")]
internal struct Velocity
{
    public float X;
}

/// <summary>Zero-field tag component: signature bit, no storage column.</summary>
[Component("test.player")]
internal struct PlayerTag
{
}
