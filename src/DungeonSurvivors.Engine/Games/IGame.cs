using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Games;

[Obsolete]
public interface IGame
{
    void Load();
    void Update(float deltaTime);
    void BuildRenderFrame(RenderFrame frame);
    void Unload();
}