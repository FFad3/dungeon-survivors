using System.Numerics;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Core;

public abstract class EngineApplicationBase : IEngineApplication
{
    private bool _isInitialized;
    private readonly SceneManager _scenes = new();
    protected Camera2D MainCamera { get; } = new(Vector2.Zero);

    protected ISceneNavigator Scenes => _scenes;
    protected ApplicationContext Context { get; private set; } = null!;

    public void Initialize(ApplicationContext context)
    {
        Context = context;
        OnInitialize(context);
        _scenes.Start(CreateInitialScene());
        _isInitialized = true;
    }

    public void Update(in UpdateContext context)
    {
        EnsureInitialized();

        OnBeforeUpdate(context);
        _scenes.Update(context);
        OnAfterUpdate(context);
    }

    public void BuildFrame(RenderFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        EnsureInitialized();

        frame.AddView(CreateMainView());

        OnBeforeBuildFrame(frame);
        _scenes.BuildFrame(frame);
        OnAfterBuildFrame(frame);
    }

    public void Shutdown()
    {
        if (!_isInitialized)
        {
            return;
        }

        try
        {
            _scenes.Shutdown();
            OnShutdown();
        }
        finally
        {
            Context = null!;
            _isInitialized = false;
        }
    }

    protected virtual RenderView CreateMainView()
    {
        var viewport = Viewport.New(
            0,
            0,
            Context.Window.Width,
            Context.Window.Height);

        return new RenderView(
            viewport,
            MainCamera,
            RenderLayer.All);
    }

    /// <summary>
    /// Tworzy scenę początkową aplikacji.
    /// </summary>
    protected abstract Func<IScene> CreateInitialScene();

    protected virtual void OnInitialize(ApplicationContext context)
    {
    }

    protected virtual void OnBeforeUpdate(in UpdateContext context)
    {
    }

    protected virtual void OnAfterUpdate(in UpdateContext context)
    {
    }

    protected virtual void OnBeforeBuildFrame(RenderFrame frame)
    {
    }

    protected virtual void OnAfterBuildFrame(RenderFrame frame)
    {
    }

    protected virtual void OnShutdown()
    {
    }

    private void EnsureInitialized()
    {
        if (!_isInitialized)
        {
            throw new InvalidOperationException(
                "Application has not been initialized.");
        }
    }
}