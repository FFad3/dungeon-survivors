namespace DungeonSurvivors.Engine.Scenes;

public interface IScene
{
    void Load(ISceneContext context);
    void Unload(ISceneContext context);
}

//TODO:
// Scene - opisuje co powinno sie znaleźć w świecie <- serialziable
// SceneInstance - instancja załadowanej sceny pamięta co utworzyła żeby to potem usunąć