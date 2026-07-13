namespace DungeonSurvivors.Engine.Input;

//TODO Create abstraction for input allow also for checking the input in proper way
public readonly struct InputSnapshot
{
    private readonly KeyboardState _currentKeyboard;
    private readonly KeyboardState _previousKeyboard;

    public InputSnapshot(
        KeyboardState currentKeyboard,
        KeyboardState previousKeyboard)
    {
        _currentKeyboard = currentKeyboard;
        _previousKeyboard = previousKeyboard;
    }

    public bool IsKeyDown(Key key)
    {
        return _currentKeyboard.IsDown(key);
    }

    public bool IsKeyPressed(Key key)
    {
        return _currentKeyboard.IsDown(key)
               && !_previousKeyboard.IsDown(key);
    }

    public bool IsKeyReleased(Key key)
    {
        return !_currentKeyboard.IsDown(key)
               && _previousKeyboard.IsDown(key);
    }
}

public class Key
{
}

public class KeyboardState
{
    public bool IsDown(Key key)
    {
        throw new NotImplementedException();
    }
}