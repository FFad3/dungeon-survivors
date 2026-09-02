using System.Numerics;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// One character's art: a still for each of the eight facings, a run cycle, and
/// the swing.
/// </summary>
/// <remarks>
/// Shared and immutable — every zombie points at the same instance, so the atlas
/// is resolved once at load instead of by string every frame.
///
/// The generator exports run cycles for south, south-east and east only. Mirroring
/// covers the western half, which leaves the three northward facings with no run
/// art at all; those fall back to the east cycle, because a side-on run reads as
/// movement without contradicting the direction the way a south-facing one would.
/// The stills cover all eight directions natively, so a standing character always
/// faces correctly. The swing exists in the south direction only and plays whatever
/// way the character is aiming.
/// </remarks>
public sealed class CharacterArt
{
    /// Ordered to match the octant index from <see cref="OctantOf"/>, which starts
    /// at east and turns clockwise on screen.
    private static readonly string[] RotationOrder =
    [
        "east", "south-east", "south", "south-west",
        "west", "north-west", "north", "north-east",
    ];

    /// Which exported run cycle stands in for each octant, and whether it has to be
    /// mirrored to get there. Indexed the same way as <see cref="RotationOrder"/>.
    private static readonly (string Clip, bool FlipX)[] RunSources =
    [
        ("Run_east", false),        // east
        ("Run_south-east", false),  // south-east
        ("Run_south", false),       // south
        ("Run_south-east", true),   // south-west — mirrored south-east
        ("Run_east", true),         // west       — mirrored east
        ("Run_east", true),         // north-west — no north art, side-on mirrored
        ("Run_east", false),        // north      — no north art, side-on
        ("Run_east", false),        // north-east — no north art, side-on
    ];

    private readonly Sprite[] _stills = new Sprite[RotationOrder.Length];
    private readonly SpriteAnimationClip?[] _runs = new SpriteAnimationClip?[RunSources.Length];
    private readonly bool[] _runFlips = new bool[RunSources.Length];

    public CharacterArt(SpriteAtlas atlas, Vector2 size, string attackClip = "Attack_south")
    {
        ArgumentNullException.ThrowIfNull(atlas);

        for (var i = 0; i < RotationOrder.Length; i++)
            _stills[i] = atlas[$"rotation_{RotationOrder[i]}"];

        for (var i = 0; i < RunSources.Length; i++)
        {
            var (clipName, flip) = RunSources[i];

            // Missing run art is not fatal: the character just holds its still.
            atlas.TryGetAnimation(clipName, out var clip);

            _runs[i] = clip;
            _runFlips[i] = flip;
        }

        Attack = atlas.GetAnimation(attackClip);
        Size = size;
    }

    public SpriteAnimationClip Attack { get; }

    /// <summary>Destination size in world units.</summary>
    public Vector2 Size { get; }

    public Sprite Still(Vector2 facing) => _stills[OctantOf(facing)];

    /// <summary>Run cycle for a facing, and whether it has to be mirrored.</summary>
    public bool TryRun(Vector2 facing, out SpriteAnimationClip? clip, out bool flipX)
    {
        var octant = OctantOf(facing);

        clip = _runs[octant];
        flipX = _runFlips[octant];

        return clip is not null;
    }

    /// <summary>
    /// Snaps a facing vector to one of eight compass directions.
    /// </summary>
    /// <remarks>
    /// Screen space, so +Y points down and +90 degrees is south, not north.
    /// </remarks>
    private static int OctantOf(Vector2 facing)
    {
        if (facing.LengthSquared() < 1e-6f)
            return 2; // south, the resting pose

        var degrees = MathF.Atan2(facing.Y, facing.X) * (180f / MathF.PI);
        var octant = (int)MathF.Round(degrees / 45f) % 8;

        return octant < 0 ? octant + 8 : octant;
    }
}

/// <summary>Points an entity at the shared art for its character.</summary>
public struct CharacterVisual
{
    public CharacterArt? Art;
}
