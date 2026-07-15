using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

public interface ISceneRegistryBuilder
{
    void Add<TScene>(SceneId sceneId) where TScene : class, IScene;
}