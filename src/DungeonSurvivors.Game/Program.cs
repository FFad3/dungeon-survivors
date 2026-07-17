using System.Numerics;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using Color = System.Drawing.Color;

ISystem[] systems =
[
    new ExampleSceneSystem()
];

IRenderSystem[] renderSystems =
[
    new DebugRenderSystem()
];

using var window = new RaylibWindow(new WindowSettings());
var renderer = new RaylibRendererV2();
var host = Engine.Create(window, renderer, systems, renderSystems);
host.Run();


public sealed class ExampleSceneSystem : ISystem
{
    private bool _initialized;
    public void Update(float deltaTime, IWorldContext worldContext)
    {
        if (_initialized)
            return;

        _initialized = true;

        //Gracz z przypięta kamerą <- zmiana pozycji gracza zmienia pozycję kamery
        worldContext.Ecs.CreateActor()
            .With(Camera2DComponent.Default)
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new RectangleRenderer
            {
                Size = new Vector2(5f, 5f),
                Color = Color.Red,
                DrawOrder = 0
            });


        //powiedzmy minimapa
        worldContext.Ecs.CreateActor()
            .With(new Camera2DComponent()
            {
                Zoom = 1f,
                RenderOrder = 1
            })
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new RelativeViewport(0.3f,0f,0.3f,0.3f));
        
        // jakies gówno
        worldContext.Ecs.CreateActor()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new RectangleRenderer
            {
                Size = new Vector2(30f, 30f),
                Color = Color.Blue,
                DrawOrder = -1
            });
    }
}

public sealed class DebugRenderSystem : IRenderSystem
{
    public void Collect(IRenderQueue renderQueue, IWorldContext worldContext)
    {
        //renderer.DrawRectangle(new Rectangle2D(300, 300, 400, 400), Color.Red);
    }
}