using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Games.Scenes;

[Obsolete]
public sealed class SceneManager : ISceneNavigator
{
    private IScene? _current;
    private IScene? _pending;

    public IScene? Current => _current;

    public void Start(IScene initialScene)
    {
        ArgumentNullException.ThrowIfNull(initialScene);

        if (_current is not null)
            throw new InvalidOperationException("SceneManager has already been started.");

        ChangeNow(initialScene);
    }

    public void Change(IScene nextScene)
    {
        ArgumentNullException.ThrowIfNull(nextScene);

        _pending = nextScene;
    }

    public void Update(float deltaTime)
    {
        _current?.Update(deltaTime);

        ApplyPendingChange();
    }

    public void BuildRenderFrame(RenderFrame frame)
    {
        _current?.BuildRenderFrame(frame);
    }

    public void Clear()
    {
        _pending = null;

        _current?.Unload();
        _current = null;
    }

    private void ApplyPendingChange()
    {
        if (_pending is null)
            return;

        var next = _pending;
        _pending = null;

        ChangeNow(next);
    }

    private void ChangeNow(IScene scene)
    {
        _current?.Unload();

        _current = scene;

        var ctx = new SceneContext(this);
        _current.Load(ctx);
    }
}