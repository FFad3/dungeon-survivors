namespace DungeonSurvivors.Engine.Scenes;

public interface IScene
{
    void Load(ISceneContext context);
    void Unload(ISceneContext context);
}