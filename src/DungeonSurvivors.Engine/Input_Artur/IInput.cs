namespace DungeonSurvivors.Engine.Input_Artur;

/// <summary>
/// Widok wejścia przeznaczony dla kodu gry.
/// </summary>
/// <remarks>
/// Interfejs udostępnia wyłącznie zapytania o stan bieżącej klatki.
/// Aktualizacją stanu zajmuje się silnik — kod gry nie ma możliwości
/// zmiany stanu wejścia.
/// </remarks>
public interface IInput
{
    /// <summary>
    /// Określa, czy klawisz jest wciśnięty w bieżącej klatce.
    /// </summary>
    bool IsKeyDown(Key key);

    /// <summary>
    /// Określa, czy klawisz został wciśnięty w bieżącej klatce
    /// (w poprzedniej był zwolniony).
    /// </summary>
    bool IsKeyPressed(Key key);

    /// <summary>
    /// Określa, czy klawisz został zwolniony w bieżącej klatce
    /// (w poprzedniej był wciśnięty).
    /// </summary>
    bool IsKeyReleased(Key key);
}
