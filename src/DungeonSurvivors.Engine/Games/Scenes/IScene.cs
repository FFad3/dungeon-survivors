using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Games.Scenes;

[Obsolete]
public interface IScene
{
    void Load(SceneContext context);
    void Unload();
    void Update(float deltaTime);
    void BuildRenderFrame(IFrame frame);
}
[Obsolete]
public abstract class Scene : IScene
{
    protected SceneContext Context { get; private set; } = null!;

    public void Load(SceneContext context)
    {
        Context = context;
        OnLoad();
    }

    public void Unload()
    {
        OnUnload();
    }

    protected virtual void OnUnload()
    {
    }

    protected virtual void OnLoad()
    {
    }

    public virtual void Update(float deltaTime)
    {
        
    }

    public virtual void BuildRenderFrame(IFrame frame)
    {
    }
}