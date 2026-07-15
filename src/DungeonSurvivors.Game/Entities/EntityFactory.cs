using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Game.Entities;

/// <summary>
/// Single place that knows how to assemble the game's entities from components.
/// Callers ask for a "player" or an "enemy"; the component recipe lives here so
/// scenes and systems stay free of construction detail.
/// </summary>
public static class EntityFactory
{
    // private const float BodyRadius = 32f;
    // private static readonly Vector2 BodySize = new(64f, 64f);
    //
    // public static Entity CreatePlayer(World world, Vector2 position) =>
    //     world.NewEntity()
    //         .With(new PlayerTag())
    //         .With(new MoveInput2D())
    //         .With(new Velocity2D())
    //         .With(new MoveSpeed { Value = 120f })
    //         .With(new Transform2D { Position = position })
    //         .With(new Collider2D { Radius = BodyRadius })
    //         .With(new CollisionMask { Layer = CollisionLayers.Player, Reports = CollisionLayers.Enemy })
    //         .With(new Rectangle2D { Size = BodySize, Color = Color.Blue, Layer = 0 })
    //         .Instance;
    //
    // public static Entity CreateEnemy(World world, Vector2 position, float speed) =>
    //     world.NewEntity()
    //         .With(new EnemyTag())
    //         .With(new MoveInput2D())
    //         .With(new Velocity2D())
    //         .With(new MoveSpeed { Value = speed })
    //         .With(new Transform2D { Position = position })
    //         .With(new Collider2D { Radius = BodyRadius })
    //         .With(new CollisionMask { Layer = CollisionLayers.Enemy, Reports = CollisionLayers.Player })
    //         .With(new Rectangle2D { Size = BodySize, Color = Color.Red, Layer = 0 })
    //         .Instance;
}