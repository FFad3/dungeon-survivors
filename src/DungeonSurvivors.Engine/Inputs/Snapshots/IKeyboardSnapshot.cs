namespace DungeonSurvivors.Engine.Inputs.Snapshots;

public interface IKeyboardSnapshot
{
    bool IsKeyDown(Key key);

    bool WasKeyPressed(Key key);

    bool WasKeyReleased(Key key);
}