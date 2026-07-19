using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering;

internal readonly record struct RenderViewDescription(
    Camera2D Camera,
    Viewport Viewport,
    int RenderOrder
);