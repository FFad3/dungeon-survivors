using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Scenes;

/// <summary>
/// Zarządza cyklem życia aktywnej sceny aplikacji.
/// </summary>
/// <remarks>
/// Manager przechowuje jedną aktywną scenę.
/// Żądania zmiany sceny są odkładane i wykonywane
/// przed kolejną aktualizacją.
/// </remarks>
public sealed class SceneManager : ISceneNavigator
{
    private IScene? _currentScene;
    private Func<IScene>? _pendingSceneFactory;

    private bool _isStarted;
    private bool _isShuttingDown;

    /// <summary>
    /// Określa, czy manager został uruchomiony.
    /// </summary>
    public bool IsStarted => _isStarted;

    /// <summary>
    /// Uruchamia manager i ładuje scenę początkową.
    /// </summary>
    /// <param name="initialSceneFactory">
    /// Fabryka tworząca scenę początkową.
    /// </param>
    public void Start(Func<IScene> initialSceneFactory)
    {
        ArgumentNullException.ThrowIfNull(initialSceneFactory);

        if (_isStarted)
        {
            throw new InvalidOperationException(
                "Scene manager is already started.");
        }

        _isStarted = true;
        _pendingSceneFactory = initialSceneFactory;

        ApplyPendingSceneChange();
    }

    /// <inheritdoc />
    public void ChangeScene(Func<IScene> sceneFactory)
    {
        ArgumentNullException.ThrowIfNull(sceneFactory);

        EnsureStarted();

        if (_isShuttingDown)
        {
            throw new InvalidOperationException(
                "Cannot change scene while the scene manager is shutting down.");
        }

        // Jeżeli w jednej klatce pojawi się kilka żądań,
        // ostatnie żądanie wygrywa.
        _pendingSceneFactory = sceneFactory;
    }

    /// <summary>
    /// Aktualizuje aktywną scenę.
    /// </summary>
    public void Update(in UpdateContext context)
    {
        EnsureStarted();

        // Zmiana zgłoszona w poprzedniej klatce jest wykonywana
        // przed aktualizacją nowej sceny.
        ApplyPendingSceneChange();

        _currentScene!.Update(context);
    }

    /// <summary>
    /// Pozwala aktywnej scenie zbudować klatkę renderowania.
    /// </summary>
    public void BuildFrame(RenderFrame frame)
    {
        EnsureStarted();
        _currentScene!.BuildFrame(frame);
    }

    /// <summary>
    /// Kończy działanie managera i zwalnia aktywną scenę.
    /// </summary>
    public void Shutdown()
    {
        if (!_isStarted)
        {
            return;
        }

        _isShuttingDown = true;

        try
        {
            _pendingSceneFactory = null;

            _currentScene?.Unload();
            _currentScene = null;
        }
        finally
        {
            _isStarted = false;
            _isShuttingDown = false;
        }
    }

    private void ApplyPendingSceneChange()
    {
        Func<IScene>? sceneFactory = _pendingSceneFactory;

        if (sceneFactory is null)
        {
            return;
        }

        _pendingSceneFactory = null;

        IScene nextScene =
            sceneFactory()
            ?? throw new InvalidOperationException(
                "Scene factory returned null.");

        /*
         * Najpierw ładujemy nową scenę.
         *
         * Jeżeli Load() rzuci wyjątek, stara scena nadal pozostaje
         * aktywna i nie została jeszcze zwolniona.
         */
        nextScene.Load();

        IScene? previousScene = _currentScene;
        _currentScene = nextScene;

        previousScene?.Unload();
    }

    private void EnsureStarted()
    {
        if (!_isStarted)
        {
            throw new InvalidOperationException(
                "Scene manager has not been started.");
        }
    }
}