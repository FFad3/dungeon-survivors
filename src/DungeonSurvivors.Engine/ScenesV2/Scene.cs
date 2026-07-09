using DungeonSurvivors.Engine.Contracts;

namespace DungeonSurvivors.Engine.ScenesV2;

public abstract class Scene : ISceneV2
{
    protected SceneContextV2 Context { get; private set; } = null!;

    protected ISceneController Scenes => Context.Scenes;

    public void Initialize(SceneContextV2 context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));

        OnInitialize();
    }

    public void Update(float deltaTime)
    {
        OnUpdate(deltaTime);
    }

    public void Render(IRenderer renderer)
    {
        OnRender(renderer);
    }

    public void Shutdown()
    {
        OnShutdown();
    }

    protected virtual void OnInitialize()
    {
    }

    protected virtual void OnUpdate(float deltaTime)
    {
    }

    protected virtual void OnRender(IRenderer renderer)
    {
    }

    protected virtual void OnShutdown()
    {
    }
}