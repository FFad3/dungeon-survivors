using DungeonSurvivors.Engine.GameWorlds;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderSystem
{
    void Execute(GameWorld gameWorld, IRenderQueue commands);
}
