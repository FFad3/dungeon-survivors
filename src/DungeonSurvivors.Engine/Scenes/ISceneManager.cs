namespace DungeonSurvivors.Engine.Scenes;

public interface ISceneManager : ISceneNavigator , IDisposable
{
    void LoadInitial(IScene scene);
    void ApplyPendingChange();
}