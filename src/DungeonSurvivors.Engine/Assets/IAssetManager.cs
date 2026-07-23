namespace DungeonSurvivors.Engine.Assets;

/// <summary>
/// The engine's single asset authority. Every loadable resource lives under one
/// of its typed categories — <see cref="Textures"/> (textures/atlases) and
/// <see cref="Audio"/> (sounds/music, plus playback). Implemented by the
/// platform layer, which owns the native resources and hands the core opaque
/// handles; the core only ever sees the categories and their handles.
///
/// This is what systems receive as <c>context.Assets</c>: a system loads a
/// texture with <c>Assets.Textures.LoadTexture(..)</c> and plays a sound with
/// <c>Assets.Audio.PlayOneShot(..)</c>.
/// </summary>
public interface IAssetManager
{
    ITextureAssets Textures { get; }

    IAudioAssets Audio { get; }
}
