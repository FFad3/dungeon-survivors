using DungeonSurvivors.Engine.Contracts;

namespace DungeonSurvivors.Engine.ScenesV2;

public class SceneContextV2(ISceneController sceneController)
{
    public ISceneController Scenes { get; } = sceneController;
}