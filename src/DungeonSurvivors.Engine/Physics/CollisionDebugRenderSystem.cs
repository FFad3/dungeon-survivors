using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Physics;

/// <summary>
/// Draws what the solver sees: an outline per collider and an arrow along the
/// normal of every overlap it resolved this step.
/// </summary>
/// <remarks>
/// The normals are the point of this. A flipped normal separates a pair the wrong
/// way — invisible in the numbers, obvious the moment it is drawn.
/// </remarks>
public sealed class CollisionDebugRenderSystem : IRenderSystem
{
    private static readonly Color ColliderColor = Color.Lime;
    private static readonly Color NormalColor = Color.Red;

    private readonly CollisionSystem _collisions;
    private readonly float _normalLength;
    private readonly int _layer;

    /// <param name="collisions">The solver whose contacts get drawn.</param>
    /// <param name="normalLength">Arrow length in world units — overlaps are usually too shallow to see at true scale.</param>
    /// <param name="layer">Draw order. High by default so the overlay lands on top of the scene.</param>
    public CollisionDebugRenderSystem(CollisionSystem collisions, float normalLength = 16f, int layer = 1000)
    {
        ArgumentNullException.ThrowIfNull(collisions);

        _collisions = collisions;
        _normalLength = normalLength;
        _layer = layer;
    }

    public void Execute(World world, IRenderQueue commands)
    {
        DrawColliders(world, commands);
        DrawContactNormals(commands);
    }

    private void DrawColliders(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<CircleCollider>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var collider = ref entity.Get<CircleCollider>();

            commands.Enqueue(
                new DrawCircleLinesCommand(
                    new Circle2D(transform.Position, collider.Radius),
                    ColliderColor),
                _layer);
        }
    }

    private void DrawContactNormals(IRenderQueue commands)
    {
        // Contacts come from the start of the last solver step, so they show the
        // overlap that was corrected rather than the separated result.
        foreach (var contact in _collisions.Contacts)
        {
            commands.Enqueue(
                new DrawLineCommand(
                    new Line2D(contact.Point, contact.Point + contact.Normal * _normalLength),
                    2f,
                    NormalColor),
                _layer);
        }
    }
}
