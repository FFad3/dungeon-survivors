namespace DungeonSurvivors.Engine.Input_Artur;

/// <summary>
/// Klawisze rozpoznawane przez silnik, niezależne od platformy.
/// </summary>
/// <remarks>
/// Wartości nie odpowiadają kodom żadnej konkretnej biblioteki.
/// Mapowanie na kody natywne jest obowiązkiem implementacji
/// <see cref="IInputProvider"/>.
/// </remarks>
public enum Key
{
    Unknown = 0,

    A, B, C, D, E, F, G, H, I, J, K, L, M,
    N, O, P, Q, R, S, T, U, V, W, X, Y, Z,

    D0, D1, D2, D3, D4, D5, D6, D7, D8, D9,

    Up, Down, Left, Right,

    Space, Enter, Escape, Tab, Backspace,

    LeftShift, RightShift,
    LeftControl, RightControl,
    LeftAlt, RightAlt,
}
