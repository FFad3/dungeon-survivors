using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Game;

#region Physics

public struct Transform2D
{
    public Vector2 Position;
}

public struct Velocity2D
{
    public Vector2 Value;
}

public struct MoveInput2D
{
    public Vector2 Direction;
}

public struct MoveSpeed
{
    public float Value;
}

public struct Collider2D
{
    public float Radius;
}

#endregion

#region Tags

public struct EnemyTag
{
}

public struct PlayerTag
{
}

#endregion

#region Visuals

public struct Rectangle2D
{
    public Vector2 Size;
    public Color Color;
    public int Layer;
}

#endregion