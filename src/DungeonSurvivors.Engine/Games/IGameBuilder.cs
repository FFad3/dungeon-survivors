using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

public interface IGameBuilder
{
    ISceneRegistryBuilder Scenes { get; }

    ISystemRegistryBuilder Systems { get; }

    void UseInitialScene(SceneId sceneId);
}