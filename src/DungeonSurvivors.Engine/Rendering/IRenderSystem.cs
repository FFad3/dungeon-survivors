using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderSystem
{
    void Execute(IWorldContext worldContext, RenderContext context);
}