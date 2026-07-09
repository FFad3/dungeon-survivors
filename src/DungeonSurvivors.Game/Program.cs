using DungeonSurvivors.Engine.Contracts;
using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Raylib;
using DungeonSurvivors.Game.Scenes;
using IGame = DungeonSurvivors.Engine.Contracts.IGame;

var game = new Game();
var host = new RaylibGameHost();
host.Run(game);


//TODO : Wyjebać to jak poprawię engine
[Obsolete]
public class Game : GameBase
{
    protected override IScene CreateInitialScene()
    {
        return new MainScene();
    }
}


public class GameV2 : IGame
{
    public void Initialize()
    {
        throw new NotImplementedException();
    }

    public void Update(float deltaTime)
    {
        throw new NotImplementedException();
    }

    public void Render(IRenderer renderer)
    {
        throw new NotImplementedException();
    }

    public void Shutdown()
    {
        throw new NotImplementedException();
    }
}