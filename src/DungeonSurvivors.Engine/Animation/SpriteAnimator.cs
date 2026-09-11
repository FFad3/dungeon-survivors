using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.Rendering.Animation;

namespace DungeonSurvivors.Engine.Animation;

/// <summary>
/// Component that plays a <see cref="SpriteAnimationClip"/> on an entity. The
/// <see cref="SpriteAnimationSystem"/> advances it each update and writes the
/// current frame into the entity's SpriteRenderer, keeping the render path
/// unaware of time.
/// </summary>
public struct SpriteAnimator : IComponent
{
    public SpriteAnimationClip? Clip;
    public float Elapsed;
    public int FrameIndex;

    /// <summary>Playback multiplier; 1 is real-time. Non-positive is treated as 1.</summary>
    public float Speed;

    public bool Playing;

    public static SpriteAnimator Play(SpriteAnimationClip clip, float speed = 1f) => new()
    {
        Clip = clip,
        Elapsed = 0f,
        FrameIndex = 0,
        Speed = speed,
        Playing = true,
    };

    /// <summary>
    /// Switches to a different clip, restarting from its first frame. A no-op if
    /// the same clip is already playing, so it is safe to call every frame (e.g.
    /// when driving animation from movement state) without stuttering.
    /// </summary>
    public void Switch(SpriteAnimationClip clip)
    {
        if (ReferenceEquals(Clip, clip))
        {
            Playing = true;
            return;
        }

        Clip = clip;
        Elapsed = 0f;
        FrameIndex = 0;
        Playing = true;
    }
}
