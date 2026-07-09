namespace DungeonSurvivors.Engine.Contracts;

public interface IGame
{
    void Initialize();
    void Update(float deltaTime);
    void Render(IRenderer renderer);
    void Shutdown();
}