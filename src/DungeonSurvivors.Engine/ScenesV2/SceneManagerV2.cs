using DungeonSurvivors.Engine.Contracts;

namespace DungeonSurvivors.Engine.ScenesV2;

public class SceneManagerV2 : ISceneController
{
    private readonly SceneContextV2 _context;
    private ISceneV2? _currentScene;
    private ISceneV2? _pendingScene;

    public SceneManagerV2()
    {
        _context = new SceneContextV2(this);
    }

    public void SetScene(ISceneV2 scene)
    {
        _currentScene?.Shutdown();
        _currentScene = scene;
        _currentScene.Initialize(_context);
    }

    public void ChangeScene(ISceneV2 scene) => _pendingScene = scene;

    public void Update(float deltaTime)
    {
        _currentScene?.Update(deltaTime);
    }

    public void Render(IRenderer renderer)
        => _currentScene?.Render(renderer);

    public void Shutdown()
    {
        _currentScene?.Shutdown();
        _currentScene = null;
        _pendingScene = null;
    }

    private void ProcessPendingSceneChange()
    {
        if (_pendingScene is null)
            return;


        var nextScene = _pendingScene;
        _pendingScene = null;

        _currentScene?.Shutdown();

        _currentScene = nextScene;
        _currentScene.Initialize(_context);
    }
}