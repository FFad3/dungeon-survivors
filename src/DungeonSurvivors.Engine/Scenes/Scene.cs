using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Audio;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Scenes;

public class Scene : IScene
{
    private bool _isLoaded;
    protected ISceneNavigator Navigator { get; }
    protected IAssetManager Assets { get; }
    protected IAudioSystem Audio { get; }

    public Scene(ISceneNavigator navigator, IAssetManager assets, IAudioSystem audio)
    {
        Navigator = navigator;
        Assets = assets;
        Audio = audio;
    }

    protected bool IsLoaded => _isLoaded;

    public void Load()
    {
        if (_isLoaded)
            throw new InvalidOperationException("Scene is already loaded.");

        OnLoad();
        _isLoaded = true;
    }

    public void Update(in UpdateContext context)
    {
        EnsureLoaded();
        OnUpdate(context);
    }

    public void BuildFrame(RenderFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        EnsureLoaded();

        OnBuildFrame(frame);
    }

    public void Unload()
    {
        if (!_isLoaded)
        {
            return;
        }

        try
        {
            OnUnload();
        }
        finally
        {
            _isLoaded = false;
        }
    }

    protected virtual void OnLoad()
    {
    }

    protected virtual void OnUpdate(in UpdateContext context)
    {
    }

    protected virtual void OnBuildFrame(RenderFrame frame)
    {
    }

    protected virtual void OnUnload()
    {
    }

    private void EnsureLoaded()
    {
        if (!_isLoaded) throw new InvalidOperationException("Scene has not been loaded.");
    }
}