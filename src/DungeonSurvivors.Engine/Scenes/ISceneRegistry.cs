namespace DungeonSurvivors.Engine.Scenes;

internal interface ISceneRegistry
{
    Type GetSceneType(SceneId sceneId);
    bool Contains(SceneId sceneId);
}