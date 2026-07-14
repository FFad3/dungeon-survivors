namespace DungeonSurvivors.Engine.Scenes;

internal sealed class SceneManager : ISceneManager
{
    private readonly ISceneContext _context;

    private IScene? _currentScene;
    private IScene? _pendingScene;
    private bool _isDisposed;

    public SceneManager(ISceneContext context)
    {
        _context = context
                   ?? throw new ArgumentNullException(nameof(context));
    }

    public void LoadInitial(IScene scene)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        ArgumentNullException.ThrowIfNull(scene);

        if (_currentScene is not null)
        {
            throw new InvalidOperationException(
                "An initial scene has already been loaded.");
        }

        scene.Load(_context);
        _currentScene = scene;
    }

    public void ChangeTo(IScene scene)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        ArgumentNullException.ThrowIfNull(scene);

        _pendingScene = scene;
    }

    public void ApplyPendingChange()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_pendingScene is null)
        {
            return;
        }

        _currentScene?.Unload(_context);

        _currentScene = _pendingScene;
        _pendingScene = null;

        _currentScene.Load(_context);
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        try
        {
            _currentScene?.Unload(_context);
        }
        finally
        {
            _currentScene = null;
            _pendingScene = null;
            _isDisposed = true;
        }
    }
}