namespace DungeonSurvivors.Engine.Scenes;

public interface ISceneManager : ISceneNavigator , IDisposable
{
    void LoadInitial(SceneId scene);
    void ApplyPendingChange();
}