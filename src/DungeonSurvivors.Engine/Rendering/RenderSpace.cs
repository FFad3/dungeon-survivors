namespace DungeonSurvivors.Engine.Rendering;

/// <summary>
/// Which coordinate space a draw runs in. World items are transformed by the
/// camera (they live in the game world); Screen items are drawn straight to the
/// framebuffer (HUD, menus) so they never move or zoom with the camera.
/// The renderer switches the camera transform on/off as this changes.
/// </summary>
public enum RenderSpace : byte
{
    World,
    Screen,
}
