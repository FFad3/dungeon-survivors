using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Sprites;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// Texture sub-store behind <see cref="RaylibAssetManager"/>: owns the native
/// textures and resolves <see cref="TextureHandle"/> back to
/// <see cref="Texture2D"/> for the <see cref="RaylibRenderer"/> (both in this
/// assembly). Textures need the window/GL context, so load inside the game loop
/// rather than before <c>host.Run()</c>.
/// </summary>
internal sealed class RaylibTextureAssets : ITextureAssets, IDisposable
{
    private readonly List<Texture2D> _textures = [];

    public TextureHandle LoadTexture(string path)
    {
        var texture = Raylib_cs.Raylib.LoadTexture(ResolvePath(path));
        _textures.Add(texture);
        return new TextureHandle(_textures.Count - 1);
    }

    public SpriteAtlas LoadAtlas(string path)
    {
        var descriptorPath = ResolvePath(path);
        var descriptor = AtlasDescriptor.Parse(File.ReadAllText(descriptorPath));

        // The descriptor references its texture by file name, relative to itself.
        var directory = Path.GetDirectoryName(descriptorPath) ?? string.Empty;
        var texturePath = Path.Combine(directory, descriptor.Texture);

        var texture = LoadTexture(texturePath);
        return descriptor.Build(texture);
    }

    public void Unload(TextureHandle texture) => UnloadTexture(texture);

    public void Unload(SpriteAtlas atlas) => UnloadTexture(atlas.Texture);

    internal Texture2D Resolve(TextureHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _textures.Count)
            throw new ArgumentOutOfRangeException(
                nameof(handle), handle, "Texture handle does not refer to a loaded texture.");

        return _textures[handle.Id];
    }

    private void UnloadTexture(TextureHandle handle)
    {
        if (!handle.IsValid || handle.Id >= _textures.Count)
            return;

        var texture = _textures[handle.Id];
        if (texture.Id != 0)
            Raylib_cs.Raylib.UnloadTexture(texture);

        // Leave a zeroed slot so existing handles keep their index stable.
        _textures[handle.Id] = default;
    }

    // Relative asset paths resolve against the app's base directory (where
    // content is copied next to the executable), so loading works regardless of
    // the current working directory (e.g. `dotnet run` from the repo root).
    private static string ResolvePath(string path)
        => Path.IsPathRooted(path) ? path : Path.Combine(AppContext.BaseDirectory, path);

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
