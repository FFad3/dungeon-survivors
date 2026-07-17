using System.Drawing;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Rendering_OLD;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Platform.Raylib;

public class RaylibPlatform : IPlatform
{
    public IWindowFactory Windows { get; } = new RaylibWindowFactory();

    //TODO: learn wtf is even graphics device vs renderer how to build any of them for our engine
    public IGraphicsDeviceFactory Graphics { get; } = new RaylibGraphicsDeviceFactory();
    public IInputDeviceFactory Devices { get; } = new RaylibInputDeviceFactory();
}

internal sealed class RaylibGraphicsDeviceFactory : IGraphicsDeviceFactory
{
    public IGraphicsDevice Create(IWindow window) => new RaylibGraphicsDevice();
}

internal sealed class RaylibGraphicsDevice : IGraphicsDevice
{
    public void Dispose()
    {
        // TODO release managed resources here
    }

    public void BeginFrame()
    {
        throw new NotImplementedException();
    }

    public void EndFrame()
    {
        throw new NotImplementedException();
    }

    public void Clear(Color color)
    {
        throw new NotImplementedException();
    }

    public void BeginViewport(Viewport viewport)
    {
        throw new NotImplementedException();
    }

    public void EndViewport()
    {
        throw new NotImplementedException();
    }

    public void BeginCamera(Camera2D camera)
    {
        throw new NotImplementedException();
    }

    public void EndCamera()
    {
        throw new NotImplementedException();
    }
}

internal sealed class RaylibInputDeviceFactory : IInputDeviceFactory
{
    public IInputDevice Create() => new RaylibInputDevice();
}

internal sealed class RaylibInputDevice : IInputDevice
{
    public void Dispose()
    {
        // TODO release managed resources here
    }

    public IKeyboardDevice Keyboard { get; }
    public IMouseDevice Mouse { get; }
}