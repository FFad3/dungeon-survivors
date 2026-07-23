using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Assets;

/// <summary>
/// Texture-derived assets, reached via <see cref="IAssetManager.Textures"/>.
/// Loads produce opaque handles/atlases the renderer resolves internally; the
/// core never touches the native texture.
/// </summary>
public interface ITextureAssets
{
    TextureHandle LoadTexture(string path);

    SpriteAtlas LoadAtlas(string path);

    void Unload(TextureHandle texture);

    void Unload(SpriteAtlas atlas);
}
