using DungeonSurvivors.Engine.ScenesV2;

namespace DungeonSurvivors.Engine.Contracts;

public interface ISceneV2
{
    void Initialize(SceneContextV2 context);

    void Update(float deltaTime);

    void Render(IRenderer renderer);

    void Shutdown();
}