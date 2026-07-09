using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Games;

[Obsolete]
public abstract class GameBase : IGame
{
    private readonly SceneManager _scenes = new();
    protected SceneManager Scenes => _scenes;

    public void Load()
    {
        OnLoad();
        _scenes.Start(CreateInitialScene());
    }

    public void Update(float deltaTime)
    {
        _scenes.Update(deltaTime);
        OnUpdate(deltaTime);
    }

    public void BuildRenderFrame(RenderFrame frame)
    {
        _scenes.BuildRenderFrame(frame);
        OnBuildRenderFrame(frame);
    }

    public void Unload()
    {
        _scenes.Clear();
        OnUnload();
    }

    protected virtual void OnLoad()
    {
    }

    protected virtual void OnUpdate(float deltaTime)
    {
    }

    protected virtual void OnBuildRenderFrame(RenderFrame frame)
    {
    }

    protected virtual void OnUnload()
    {
    }
    
    protected abstract IScene CreateInitialScene();
}