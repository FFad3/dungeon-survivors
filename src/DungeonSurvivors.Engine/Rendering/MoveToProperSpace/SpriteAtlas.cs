using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Primitives.Sprites;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

/// <summary>
/// A named collection of sprite regions packed into a single texture, plus any
/// animation clips built from them. A load-time convenience: at runtime callers
/// pull out plain <see cref="Sprite"/> values or <see cref="SpriteAnimationClip"/>s,
/// and the atlas itself never touches the render path.
/// </summary>
public sealed class SpriteAtlas
{
    private readonly IReadOnlyDictionary<string, Sprite> _regions;
    private readonly IReadOnlyDictionary<string, SpriteAnimationClip> _animations;

    public SpriteAtlas(
        TextureHandle texture,
        IReadOnlyDictionary<string, Sprite> regions,
        IReadOnlyDictionary<string, SpriteAnimationClip> animations)
    {
        Texture = texture;
        _regions = regions;
        _animations = animations;
    }

    public TextureHandle Texture { get; }

    public Sprite this[string region] => _regions[region];

    public bool TryGetRegion(string name, out Sprite sprite) => _regions.TryGetValue(name, out sprite);

    public SpriteAnimationClip GetAnimation(string name) => _animations[name];

    public bool TryGetAnimation(string name, out SpriteAnimationClip? clip)
        => _animations.TryGetValue(name, out clip);
}
