using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Rendering;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// The single Raylib-backed <see cref="IAssetManager"/> for the engine — one
/// entry point that exposes every asset category. It owns the focused
/// sub-stores (<see cref="ITextureAssets"/> and <see cref="IAudioAssets"/>) and
/// their native resources, and resolves texture handles for the
/// <see cref="RaylibRenderer"/> (same assembly).
///
/// Loading needs the relevant device/context to exist first: textures need the
/// window's GL context (<see cref="RaylibWindow"/>), audio needs the audio
/// device (<see cref="RaylibAudioDevice"/>). Load inside the game loop rather
/// than before <c>host.Run()</c>.
/// </summary>
public sealed class RaylibAssetManager : IAssetManager, IDisposable
{
    private readonly RaylibTextureAssets _textures = new();
    private readonly RaylibAudioAssets _audio = new();

    public ITextureAssets Textures => _textures;

    public IAudioAssets Audio => _audio;

    internal Texture2D Resolve(TextureHandle handle) => _textures.Resolve(handle);

    public void Dispose()
    {
        _audio.Dispose();
        _textures.Dispose();
    }
}
