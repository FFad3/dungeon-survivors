using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

/// <summary>
/// The slice of the world a camera can currently see, in world units.
/// </summary>
/// <remarks>
/// Render systems are handed the world and a command queue and nothing else — no
/// window size, no camera, because the same commands are replayed once per view.
/// Anything that wants to cull therefore needs the visible rectangle to already
/// be in the world, which is what <see cref="CameraBoundsSystem"/> puts here.
///
/// Opt-in: only cameras carrying this component get it filled in. A camera that
/// never feeds a culling system does not pay for one.
/// </remarks>
public struct CameraBounds
{
    public Rectangle2D World;

    /// <summary>
    /// The rectangle covering every camera that reports bounds.
    /// </summary>
    /// <remarks>
    /// A union rather than a per-camera pass, because the command queue is shared:
    /// a tile dropped for being off-screen is dropped for every view, so the only
    /// safe thing to cull against is everything the frame might show.
    /// </remarks>
    public static bool TryUnion(World world, out Rectangle2D union)
    {
        var found = false;
        var minX = float.MaxValue;
        var minY = float.MaxValue;
        var maxX = float.MinValue;
        var maxY = float.MinValue;

        foreach (var entity in world.Query().With<CameraBounds>())
        {
            ref readonly var bounds = ref entity.Get<CameraBounds>();

            if (bounds.World.Width <= 0f || bounds.World.Height <= 0f)
                continue;

            minX = MathF.Min(minX, bounds.World.X);
            minY = MathF.Min(minY, bounds.World.Y);
            maxX = MathF.Max(maxX, bounds.World.X + bounds.World.Width);
            maxY = MathF.Max(maxY, bounds.World.Y + bounds.World.Height);
            found = true;
        }

        union = found
            ? new Rectangle2D(minX, minY, maxX - minX, maxY - minY)
            : default;

        return found;
    }
}
