namespace DungeonSurvivors.Engine.Input_Artur;

/// <summary>
/// Platformowe źródło stanu urządzeń wejściowych.
/// </summary>
/// <remarks>
/// Implementacja odpytuje urządzenia w chwili wywołania i zwraca
/// ich niemutowalny obraz. Provider nie przechowuje historii —
/// stanem między klatkami zarządza <see cref="InputManager"/>.
/// </remarks>
public interface IInputProvider
{
    /// <summary>
    /// Zwraca bieżący stan klawiatury.
    /// </summary>
    KeyboardState PollKeyboard();
}
