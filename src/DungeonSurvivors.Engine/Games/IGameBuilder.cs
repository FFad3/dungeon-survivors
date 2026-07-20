using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

public interface IGameBuilder
{
    ISceneRegistryBuilder Scenes { get; }

    ISystemScheduleBuilder Systems { get; }

    void UseInitialScene(SceneId sceneId);
}