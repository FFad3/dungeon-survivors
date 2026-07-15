namespace DungeonSurvivors.Engine.Scenes;

internal interface ISceneFactory
{
    IScene Create(SceneId sceneId);
}