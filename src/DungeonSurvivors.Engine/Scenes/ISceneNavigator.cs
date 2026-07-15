namespace DungeonSurvivors.Engine.Scenes;

public interface ISceneNavigator
{
    SceneId? CurrentSceneId { get; }
    void ChangeTo(SceneId scene);
}