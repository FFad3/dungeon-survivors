using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Rendering.Sprites;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// Raylib-backed asset manager. Owns the native textures and hands the engine
/// core opaque <see cref="TextureHandle"/>s; the <see cref="RaylibRenderer"/>
/// resolves those handles back to <see cref="Texture2D"/> at draw time via
/// <see cref="Resolve"/> (both live in this assembly).
///
/// Textures must be loaded after the window/GL context exists, so loading is
/// expected to happen inside the game loop rather than before <c>host.Run()</c>.
/// </summary>
public sealed class RaylibAssetManager : IAssetManager, IDisposable
{
    private readonly List<Texture2D> _textures = [];

    public TextureHandle LoadTexture(string path)
    {
        var texture = Raylib_cs.Raylib.LoadTexture(ResolvePath(path));
        _textures.Add(texture);
        return new TextureHandle(_textures.Count - 1);
    }

    public SpriteAtlas LoadAtlas(string descriptorPath)
    {
        descriptorPath = ResolvePath(descriptorPath);

        var descriptor = AtlasDescriptor.Parse(File.ReadAllText(descriptorPath));

        // The descriptor references its texture by file name, relative to itself.
        var directory = Path.GetDirectoryName(descriptorPath) ?? string.Empty;
        var texturePath = Path.Combine(directory, descriptor.Texture);

        var texture = LoadTexture(texturePath);
        return descriptor.Build(texture);
    }

    // Relative asset paths resolve against the app's base directory (where
    // content is copied next to the executable), so loading works regardless
    // of the current working directory (e.g. `dotnet run` from the repo root).
    private static string ResolvePath(string path)
        => Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);

    public void UnloadTexture(TextureHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _textures.Count)
            return;

        var texture = _textures[handle.Id];
        if (texture.Id != 0)
            Raylib_cs.Raylib.UnloadTexture(texture);

        // Leave a zeroed slot so existing handles keep their index stable.
        _textures[handle.Id] = default;
    }

    internal Texture2D Resolve(TextureHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _textures.Count)
            throw new ArgumentOutOfRangeException(
                nameof(handle), handle, "Texture handle does not refer to a loaded texture.");

        return _textures[handle.Id];
    }

    public void Dispose()
    {
        foreach (var texture in _textures)
        {
            if (texture.Id != 0)
                Raylib_cs.Raylib.UnloadTexture(texture);
        }

        _textures.Clear();
    }
}
