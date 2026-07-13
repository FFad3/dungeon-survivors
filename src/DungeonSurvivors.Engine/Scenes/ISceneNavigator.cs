namespace DungeonSurvivors.Engine.Scenes;

public interface ISceneNavigator
{
    void ChangeScene(Func<IScene> scene);
}