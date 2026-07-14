using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

public interface IGame
{
    void Configure(IGameBuilder builder);
    IScene CreateInitialScene();
}