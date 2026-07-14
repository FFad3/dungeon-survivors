namespace DungeonSurvivors.Engine.Input_Artur;

/// <summary>
/// Zarządza stanem wejścia między klatkami.
/// </summary>
/// <remarks>
/// Klasa przechowuje stan bieżącej i poprzedniej klatki, dzięki czemu
/// potrafi odróżnić klawisz trzymany od wciśniętego lub zwolnionego
/// w tej klatce. <see cref="Update"/> jest wywoływane wyłącznie przez
/// silnik, raz na klatkę. Kod gry widzi tę klasę jako <see cref="IInput"/>.
/// </remarks>
public sealed class InputManager : IInput
{
    private readonly IInputProvider _provider;

    private KeyboardState _current = KeyboardState.Empty;
    private KeyboardState _previous = KeyboardState.Empty;

    public InputManager(IInputProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _provider = provider;
    }

    /// <summary>
    /// Niemutowalny obraz stanu wejścia dla bieżącej klatki.
    /// </summary>
    public InputSnapshot Snapshot => new(_current, _previous);

    /// <summary>
    /// Odpytuje provider i przesuwa stan o jedną klatkę.
    /// </summary>
    public void Update()
    {
        _previous = _current;
        _current = _provider.PollKeyboard();
    }

    public bool IsKeyDown(Key key) => Snapshot.IsKeyDown(key);

    public bool IsKeyPressed(Key key) => Snapshot.IsKeyPressed(key);

    public bool IsKeyReleased(Key key) => Snapshot.IsKeyReleased(key);
}
