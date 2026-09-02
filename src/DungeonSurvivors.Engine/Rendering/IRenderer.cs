using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering;

/// <summary>
/// Defines the rendering operations used to produce a single frame.
/// </summary>
public interface IRenderer
{
    /// <summary>
    /// Begins a new rendering frame.
    /// </summary>
    /// <remarks>
    /// Must be called before any drawing operations.
    /// Every successful call must be paired with <see cref="EndFrame"/>.
    /// </remarks>
    void BeginFrame();

    /// <summary>
    /// Clears the current render target using the specified color.
    /// </summary>
    /// <param name="color">The color used to clear the render target.</param>
    void Clear(Color color);

    /// <summary>
    /// Sets the screen-space region in which subsequent drawing operations
    /// are allowed to produce pixels.
    /// </summary>
    /// <param name="viewport">
    /// The viewport rectangle, expressed in render-target pixels.
    /// </param>
    /// <remarks>
    /// Setting a viewport replaces the previously active viewport.
    /// The viewport remains active until another viewport is set or the frame ends.
    /// </remarks>
    void SetViewport(in Viewport viewport);

    /// <summary>
    /// Begins rendering using the specified two-dimensional camera.
    /// </summary>
    /// <param name="camera">
    /// The camera defining the world-to-screen transformation.
    /// </param>
    /// <remarks>
    /// Every successful call must be paired with <see cref="EndCamera"/>.
    /// </remarks>
    void BeginCamera(in Camera2D camera);

    /// <summary>
    /// Ends the currently active camera transformation and restores
    /// screen-space rendering.
    /// </summary>
    void EndCamera();

    /// <summary>
    /// Completes the current rendering frame and presents its contents.
    /// </summary>
    /// <remarks>
    /// Must be called after <see cref="BeginFrame"/>.
    /// No camera should remain active when this method is called.
    /// </remarks>
    void EndFrame();

    void DrawFrameRate(int x, int y);

    void DrawRectangle(in Rectangle2D rectangle, in Color color);

    void DrawCircle(in Circle2D circle, in Color color);
    
    void DrawCircleLines(in Circle2D circle, in Color color);

    void DrawLine(in Line2D line, float thickness, in Color color);
    void DrawRectangleLines(in Rectangle2D rectangle, float thickness, in Color color);

    /// <summary>
    /// Draws a sub-rectangle of a texture into a destination rectangle, tinted.
    /// The texture is identified by an opaque handle the renderer resolves internally.
    /// </summary>
    /// <param name="flipX">Mirrors the sprite horizontally.</param>
    void DrawSprite(
        in TextureHandle texture,
        in Rectangle2D source,
        in Rectangle2D destination,
        in Color tint,
        bool flipX = false);
}