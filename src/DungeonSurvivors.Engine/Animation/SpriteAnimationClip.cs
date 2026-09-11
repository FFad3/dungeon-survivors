using DungeonSurvivors.Engine.Rendering.Primitives.Sprites;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Rendering.Animation;

/// <summary>
/// An ordered sequence of sprite frames with a per-frame duration — the runtime
/// form every animated source (GIF, sprite-sheet) bakes down to. Immutable and
/// shareable across all entities that play it.
/// </summary>
public sealed class SpriteAnimationClip
{
    public SpriteAnimationClip(string name, Sprite[] frames, float[] frameDurations, bool loop = true)
    {
        ArgumentNullException.ThrowIfNull(frames);
        ArgumentNullException.ThrowIfNull(frameDurations);

        if (frames.Length == 0)
            throw new ArgumentException("A clip needs at least one frame.", nameof(frames));

        if (frames.Length != frameDurations.Length)
            throw new ArgumentException(
                "Frame and duration counts must match.", nameof(frameDurations));

        Name = name;
        Frames = frames;
        FrameDurations = frameDurations;
        Loop = loop;

        var total = 0f;
        foreach (var d in frameDurations)
            total += d;
        TotalDuration = total;
    }

    public string Name { get; }

    /// <summary>The frames in play order. Indexed directly by the animation system.</summary>
    public Sprite[] Frames { get; }

    /// <summary>Seconds each frame is shown; parallel to <see cref="Frames"/>.</summary>
    public float[] FrameDurations { get; }

    public bool Loop { get; }

    public float TotalDuration { get; }
}
