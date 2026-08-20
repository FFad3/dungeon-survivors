using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderSystem
{
    void Execute(World world, IRenderQueue commands);
}
