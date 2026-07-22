namespace DungeonSurvivors.Engine.Rendering.Animation;

/// <summary>
/// Component that plays a <see cref="SpriteAnimationClip"/> on an entity. The
/// <see cref="SpriteAnimationSystem"/> advances it each update and writes the
/// current frame into the entity's SpriteRenderer, keeping the render path
/// unaware of time.
/// </summary>
public struct SpriteAnimator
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
}
