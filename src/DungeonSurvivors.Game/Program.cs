using DungeonSurvivors.Engine;
using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Worlds;

var game = new MyGame();
var settings = new EngineSettings();
var platform = new RaylibPlatform();
Engine.Run(game, settings, platform);


public static class SceneIds
{
    public static readonly SceneId MainMenu = new("main-menu");

    public static readonly SceneId Gameplay = new("gameplay");
}

public sealed class MyGame : IGame
{
    public void Configure(IGameBuilder builder)
    {
        builder.Scenes.Add<MainMenuScene>(SceneIds.MainMenu);
        builder.Scenes.Add<GameplayScene>(SceneIds.Gameplay);

        builder.Systems.Add<PlayerMovementSystem>(
            UpdateStage.Update,
            order: 100);

        builder.UseInitialScene(SceneIds.MainMenu);
    }
}

public class PlayerMovementSystem : IGameSystem
{
    public void Update(IWorld world, float deltaTime)
    {
        throw new NotImplementedException();
    }
}

public class GameplayScene : IScene
{
    public void Load(ISceneContext context)
    {
        throw new NotImplementedException();
    }

    public void Unload(ISceneContext context)
    {
        throw new NotImplementedException();
    }
}

public class MainMenuScene : IScene
{
    public void Load(ISceneContext context)
    {
        //throw new NotImplementedException();
    }

    public void Unload(ISceneContext context)
    {
        throw new NotImplementedException();
    }
}