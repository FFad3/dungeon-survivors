using System.Text.Json;
using System.Text.Json.Serialization;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Primitives.Sprites;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

/// <summary>
/// Serializable description of an atlas as produced by the GIF importer
/// (texture + regions + animation clips). Lives in the core so the JSON schema
/// is owned in one place; the platform layer only loads the referenced texture
/// and then calls <see cref="Build"/>.
/// </summary>
public sealed class AtlasDescriptor
{
    [JsonPropertyName("texture")] public string Texture { get; set; } = "";
    [JsonPropertyName("frameWidth")] public int FrameWidth { get; set; }
    [JsonPropertyName("frameHeight")] public int FrameHeight { get; set; }
    [JsonPropertyName("regions")] public List<AtlasRegionDescriptor> Regions { get; set; } = [];
    [JsonPropertyName("animations")] public List<AtlasAnimationDescriptor> Animations { get; set; } = [];

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static AtlasDescriptor Parse(string json)
        => JsonSerializer.Deserialize<AtlasDescriptor>(json, Options)
           ?? throw new FormatException("Atlas descriptor deserialized to null.");

    /// <summary>Resolves the descriptor against a loaded texture into a runtime atlas.</summary>
    public SpriteAtlas Build(TextureHandle texture)
    {
        var regions = new Dictionary<string, Sprite>(Regions.Count);
        foreach (var region in Regions)
        {
            regions[region.Name] = new Sprite(
                texture,
                new Rectangle2D(region.X, region.Y, region.W, region.H));
        }

        var animations = new Dictionary<string, SpriteAnimationClip>(Animations.Count);
        foreach (var animation in Animations)
        {
            var frames = new Sprite[animation.Frames.Count];
            var durations = new float[animation.Frames.Count];

            for (var i = 0; i < animation.Frames.Count; i++)
            {
                var frame = animation.Frames[i];
                if (!regions.TryGetValue(frame.Region, out var sprite))
                    throw new FormatException(
                        $"Animation '{animation.Name}' references unknown region '{frame.Region}'.");

                frames[i] = sprite;
                durations[i] = frame.Duration;
            }

            animations[animation.Name] = new SpriteAnimationClip(
                animation.Name, frames, durations, animation.Loop);
        }

        return new SpriteAtlas(texture, regions, animations);
    }
}

public sealed class AtlasRegionDescriptor
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("w")] public int W { get; set; }
    [JsonPropertyName("h")] public int H { get; set; }
}

public sealed class AtlasAnimationDescriptor
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("loop")] public bool Loop { get; set; } = true;
    [JsonPropertyName("frames")] public List<AtlasFrameDescriptor> Frames { get; set; } = [];
}

public sealed class AtlasFrameDescriptor
{
    [JsonPropertyName("region")] public string Region { get; set; } = "";
    [JsonPropertyName("duration")] public float Duration { get; set; }
}
