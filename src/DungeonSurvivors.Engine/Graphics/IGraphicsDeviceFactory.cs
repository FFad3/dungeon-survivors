using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Graphics;

public interface IGraphicsDeviceFactory
{
    IGraphicsDevice Create(IWindow window);
}