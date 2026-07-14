namespace DungeonSurvivors.Engine.Input_Artur;

/// <summary>
/// Niemutowalny obraz stanu wejścia dla pojedynczej klatki.
/// </summary>
/// <remarks>
/// Snapshot łączy stan bieżącej i poprzedniej klatki, więc odpowiada
/// na te same pytania co <see cref="IInput"/>, ale jako wartość —
/// bezpiecznie przekazywana w <see cref="Scenes.UpdateContext"/>.
/// </remarks>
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
