using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Core;

public interface IEngineApplication
{
    void Initialize(ApplicationContext context);
    void Update(in UpdateContext context);
    void BuildFrame(RenderFrame frame);
    void Shutdown();
}