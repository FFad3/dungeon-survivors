namespace DungeonSurvivors.Engine.Inputs.Devices;

public interface IKeyboardDevice
{
    bool IsKeyDown(Snapshots.Key key);
}