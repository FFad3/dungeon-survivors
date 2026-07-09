namespace DungeonSurvivors.Engine.Input;

/// <summary>
/// Platform-agnostic input contract (mirror of IRenderer). Per-frame snapshot: state is
/// stable between <see cref="NewFrame"/> calls. Device-level on purpose — action maps live
/// in the game layer.
/// </summary>
public interface IInput
{
    /// <summary>Samples devices and computes edges. Call once per frame.</summary>
    void NewFrame();

    bool IsDown(InputKey key);

    /// <summary>Went false→true this frame.</summary>
    bool WasPressed(InputKey key);

    /// <summary>Went true→false this frame.</summary>
    bool WasReleased(InputKey key);
}
