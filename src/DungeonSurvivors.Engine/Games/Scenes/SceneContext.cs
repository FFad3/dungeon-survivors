namespace DungeonSurvivors.Engine.Games.Scenes;
[Obsolete]
public sealed class SceneContext
{
    private readonly ISceneNavigator _navigator;

    internal SceneContext(ISceneNavigator navigator)
    {
        _navigator = navigator;
    }

    public void ChangeScene(IScene scene)
    {
        _navigator.Change(scene);
    }
}