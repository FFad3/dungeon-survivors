using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Platform.Raylib;

internal class RaylibWindowFactory : IWindowFactory
{
    public IWindow Create(WindowSettings settings) => new RaylibWindow(settings);
}