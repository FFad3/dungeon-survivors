using System.Numerics;
using DungeonSurvivors.Engine;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Scenes;

var game = new Game();

var engine = new Engine
(
    new RaylibWindow(),
    new RaylibRenderer(),
    game,
    new DefaultRenderPipeline()
);

engine.Run();


public class Game : EngineApplicationBase
{
    protected override Func<IScene> CreateInitialScene() => () => new TestScene();
}

public sealed class TestScene : IScene
{
    public void Load()
    {
        Console.WriteLine("TestScene loaded");
    }

    public void Update(in UpdateContext context)
    {
    }

    public void BuildFrame(RenderFrame frame)
    {
        var camera = new Camera2D(Vector2.Zero, 1f);
        frame.AddView(new RenderView(new Viewport(0, 0, 200, 200), camera, RenderLayer.All));
        frame.AddView(new RenderView(new Viewport(50, 50, 200, 200), camera, RenderLayer.All));
        frame.AddView(new RenderView(new Viewport(100, 100, 200, 200), camera, RenderLayer.All));
        frame.AddRectangle(new RectangleRenderCommand());
    }

    public void Unload()
    {
        Console.WriteLine("TestScene unloaded");
    }
}