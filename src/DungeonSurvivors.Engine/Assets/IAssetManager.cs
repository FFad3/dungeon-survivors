using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Assets;

/// <summary>
/// Loads external content into engine-usable resources, keyed by the
/// requested result type. Implemented by the platform layer (e.g. Raylib),
/// since resource creation is platform-specific; the core only ever sees the
/// returned handles/objects (e.g. <see cref="TextureHandle"/>,
/// <c>SpriteAtlas</c>). Implementations dispatch on <typeparamref name="T"/>
/// and throw <see cref="NotSupportedException"/> for types they don't know.
/// </summary>
public interface IAssetManager
{
    T Load<T>(string path);

    void Unload<T>(T asset);
}
