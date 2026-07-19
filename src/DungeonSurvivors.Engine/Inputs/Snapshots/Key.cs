namespace DungeonSurvivors.Engine.Inputs.Snapshots;

/// <summary>
/// Platform independent keyboard keys recognised by the engine.
/// </summary>
/// <remarks>
/// Values do not match any concrete backend. Mapping to native codes
/// is the responsibility of the platform <see cref="Devices.IKeyboardDevice"/>.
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
