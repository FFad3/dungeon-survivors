namespace DungeonSurvivors.Engine.Inputs.Snapshots;

public interface IInputSnapshot
{
    //TODO: change for concrete types to avoid boxing
    IKeyboardSnapshot Keyboard { get; }

    IMouseSnapshot Mouse { get; }
}