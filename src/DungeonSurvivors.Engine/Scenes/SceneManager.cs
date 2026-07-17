using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine.Scenes;

internal sealed class SceneManager : ISceneNavigator, IDisposable
{
    private readonly ILogger<SceneManager> _logger;
    private readonly ISceneContext _context;
    private readonly ISceneFactory _sceneFactory;

    private IScene? _currentScene;
    private SceneId? _currentSceneId;
    private SceneId? _pendingSceneId;

    private bool _isChanging;
    private bool _isDisposed;

    public SceneManager(
        ILogger<SceneManager> logger,
        IWorldContext worldContext,
        ISceneFactory sceneFactory)
    {
        _logger = logger;
        _sceneFactory = sceneFactory;
        _context = new SceneContext(worldContext);
        _logger.LogDebug("Scene manager created.");
    }

    public SceneId? CurrentSceneId => _currentSceneId;

    public void LoadInitial(SceneId sceneId)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        ValidateSceneId(sceneId);

        if (_currentScene is not null)
        {
            throw new InvalidOperationException(
                "An initial scene has already been loaded.");
        }

        if (_pendingSceneId is not null)
        {
            throw new InvalidOperationException(
                "Cannot load an initial scene while a scene change is pending.");
        }

        _logger.LogInformation("Loading initial scene {SceneId}.", sceneId.Value);

        var scene = CreateScene(sceneId);

        LoadScene(scene, sceneId);

        _logger.LogInformation("Initial scene {SceneId} loaded.", sceneId.Value);
    }

    public void ChangeTo(SceneId sceneId)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        ValidateSceneId(sceneId);

        if (_pendingSceneId is { } previousPendingSceneId)
        {
            _logger.LogDebug(
                "Replacing pending scene {PreviousSceneId} with {NextSceneId}.",
                previousPendingSceneId,
                sceneId);
        }
        else
        {
            _logger.LogDebug(
                "Scene change requested from {CurrentSceneId} to {NextSceneId}.",
                FormatSceneId(_currentSceneId),
                sceneId);
        }

        _pendingSceneId = sceneId;
    }

    public void ApplyPendingChange()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_pendingSceneId is not { } nextSceneId)
        {
            return;
        }

        if (_isChanging)
        {
            return;
        }

        _pendingSceneId = null;
        _isChanging = true;

        try
        {
            ChangeScene(nextSceneId);
        }
        finally
        {
            _isChanging = false;
        }
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _logger.LogDebug("Disposing scene manager.");

        try
        {
            UnloadCurrentScene();
        }
        finally
        {
            _currentScene = null;
            _currentSceneId = null;
            _pendingSceneId = null;
            _isDisposed = true;

            _logger.LogDebug("Scene manager disposed.");
        }
    }

    private void ChangeScene(SceneId nextSceneId)
    {
        var previousSceneId = _currentSceneId;

        _logger.LogInformation(
            "Changing scene from {PreviousSceneId} to {NextSceneId}.",
            FormatSceneId(previousSceneId),
            nextSceneId.Value);

        var nextScene = CreateScene(nextSceneId);

        UnloadCurrentScene();
        LoadScene(nextScene, nextSceneId);

        _logger.LogInformation("Scene changed to {SceneId}.", nextSceneId.Value);
    }

    private IScene CreateScene(SceneId sceneId)
    {
        _logger.LogDebug(
            "Creating scene {SceneId}.",
            sceneId.Value);

        try
        {
            return _sceneFactory.Create(sceneId);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to create scene {SceneId}.",
                sceneId.Value);

            throw;
        }
    }

    private void LoadScene(
        IScene scene,
        SceneId sceneId)
    {
        string sceneType = GetSceneType(scene);

        _logger.LogDebug(
            "Loading scene {SceneId} ({SceneType}).",
            sceneId,
            sceneType);

        try
        {
            scene.Load(_context);

            _currentScene = scene;
            _currentSceneId = sceneId;

            _logger.LogInformation(
                "Scene {SceneId} ({SceneType}) loaded.",
                sceneId.Value,
                sceneType);
        }
        catch (Exception exception)
        {
            _currentScene = null;
            _currentSceneId = null;

            _logger.LogError(
                exception,
                "Failed to load scene {SceneId} ({SceneType}).",
                sceneId.Value,
                sceneType);

            throw;
        }
    }

    private void UnloadCurrentScene()
    {
        if (_currentScene is null)
        {
            return;
        }

        var scene = _currentScene;
        var sceneId = _currentSceneId;
        var sceneType = GetSceneType(scene);

        _currentScene = null;
        _currentSceneId = null;

        _logger.LogDebug("Unloading scene {SceneId} ({SceneType}).", FormatSceneId(sceneId), sceneType);

        try
        {
            scene.Unload(_context);
            _logger.LogInformation("Scene {SceneId} ({SceneType}) unloaded.", FormatSceneId(sceneId), sceneType);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to unload scene {SceneId} ({SceneType}).", FormatSceneId(sceneId),
                sceneType);
            throw;
        }
    }

    private static void ValidateSceneId(SceneId sceneId)
    {
        if (string.IsNullOrWhiteSpace(sceneId.Value))
        {
            throw new ArgumentException("Scene identifier cannot be empty.", nameof(sceneId));
        }
    }

    private static string GetSceneType(IScene scene)
    {
        var sceneType = scene.GetType();
        return sceneType.FullName ?? sceneType.Name;
    }

    private static string FormatSceneId(SceneId? sceneId)
    {
        return sceneId?.ToString() ?? "<none>";
    }
}