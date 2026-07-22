using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderSystem
{
    void Execute(IWorld world, RenderContext context);
}