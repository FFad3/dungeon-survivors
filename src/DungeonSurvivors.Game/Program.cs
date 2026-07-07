using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Raylib;
using DungeonSurvivors.Game.Scenes;

var game = new Game();
var host = new RaylibGameHost();
host.Run(game);


public class Game : GameBase
{
    protected override IScene CreateInitialScene()
    {
        return new MainScene();
    }
}