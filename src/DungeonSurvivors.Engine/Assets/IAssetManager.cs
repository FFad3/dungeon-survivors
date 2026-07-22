using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Assets;

/// <summary>
/// Loads external content into engine-usable resources. Implemented by the
/// platform layer (e.g. Raylib), since resource creation is platform-specific;
/// the core only ever sees the returned handles.
/// </summary>
public interface IAssetManager
{
    /// <summary>
    /// Loads an image file into a GPU texture and returns a handle to it.
    /// Must be called after the rendering backend has been initialized.
    /// </summary>
    TextureHandle LoadTexture(string path);

    /// <summary>
    /// Releases a previously loaded texture.
    /// </summary>
    void UnloadTexture(TextureHandle handle);

    /// <summary>
    /// Loads an atlas descriptor (as produced by the GIF importer), loading the
    /// texture it references, and returns the resolved runtime atlas.
    /// </summary>
    SpriteAtlas LoadAtlas(string descriptorPath);
}
