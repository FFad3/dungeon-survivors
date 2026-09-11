using DungeonSurvivors.Engine.Animation;
using DungeonSurvivors.Engine.Rendering.Primitives.Sprites;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Rendering.Animation;

/// <summary>
/// Advances every <see cref="SpriteAnimator"/> and writes the resulting frame
/// into the entity's <see cref="SpriteRenderer"/>. Runs in an update stage, so
/// the render systems downstream see a plain, already-resolved sprite.
/// </summary>
public sealed class SpriteAnimationSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var dt = context.DeltaTime;
        context.GameWorld.Query()
            .ForEach<SpriteAnimator, SpriteRenderer>((_, animators, renderers) =>
            {
                for (int i = 0; i < animators.Length; i++)
                {
                    ref var animator = ref animators[i];
                    ref var renderer = ref renderers[i];

                    var clip = animator.Clip;
                    if (clip is null || !animator.Playing)
                        continue;

                    var speed = animator.Speed <= 0f ? 1f : animator.Speed;
                    animator.Elapsed += dt * speed;

                    // Consume as many frames as the elapsed time covers; a clamp keeps a
                    // zero-duration frame from spinning forever.
                    var duration = MathF.Max(clip.FrameDurations[animator.FrameIndex], 0.0001f);
                    while (animator.Elapsed >= duration)
                    {
                        animator.Elapsed -= duration;
                        animator.FrameIndex++;

                        if (animator.FrameIndex >= clip.Frames.Length)
                        {
                            if (clip.Loop)
                            {
                                animator.FrameIndex = 0;
                            }
                            else
                            {
                                animator.FrameIndex = clip.Frames.Length - 1;
                                animator.Playing = false;
                                break;
                            }
                        }

                        duration = MathF.Max(clip.FrameDurations[animator.FrameIndex], 0.0001f);
                    }

                    renderer.Sprite = clip.Frames[animator.FrameIndex];
                }
            });
    }
}