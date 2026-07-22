using System.Numerics;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using Color = System.Drawing.Color;

using var window = new RaylibWindow(new WindowSettings());
using var inputDevice = new RaylibInputDevice();
var renderer = new RaylibRenderer();

var host = Engine.Create(window, renderer, inputDevice, systems =>
{
    systems.Add(new ExampleSceneSystem(), UpdateStage.Update);
});

host.Run();


public sealed class ExampleSceneSystem : IGameSystem
{
    private bool _initialized;

    private float _size = 70f;
    private float _max = 100f;
    private float _min = -100f;
    private float _dir1 = 1;
    private float _dir2 = -1;
    private float _speed = 10f;

    private Actor _actor1;
    private Actor _actor2;
    private void OnInitialized(IWorldContext worldContext)
    {
        if (_initialized)
            return;

        _actor1 = worldContext.Ecs.CreateActor()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(Camera2DComponent.Default)
            .With(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(0f, 0f, 0.5f, 0.5f)
            })
            .With(new CircleRenderer()
            {
                Radius = _size/2f,
                Color = Color.Red,
                Layer = 0
            })
            .With(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size/2f, _size/2f),
                Thickness = 3f,
                Color = Color.Blue,
                Layer = 0
            })
            .Build();


        _actor2 = worldContext.Ecs.CreateActor()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(Camera2DComponent.Default)
            .With(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(0.5f, 0f, 0.5f, 0.5f)
            })
            .With(new RectangleRenderer()
            {
                Size =  new Vector2(_size, _size),
                Color = Color.Blue,
                Layer = 0
            })
            .With(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size/2f, _size/2f),
                Thickness = 3f,
                Color = Color.Red,
                Layer = 0
            })
            .Build();


        worldContext.Ecs.CreateActor()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new Camera2DComponent()
            {
                Zoom = 1.5f
            })
            .With(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(0f, 0.5f, 1f, 0.5f)
            });
        
        var columnCount = (int)MathF.Ceiling((_max - _min) / _size);
        var rowCount = columnCount;

        for (var row = 0; row < rowCount; row++)
        {
            for (var column = 0; column < columnCount; column++)
            {
                var position = new Vector2(
                    _min + column * _size,
                    _min + row * _size);

                var isDark = (row + column) % 2 == 0;

                worldContext.Ecs.CreateActor()
                    .With(new Transform2D
                    {
                        Position = position
                    })
                    .With(new RectangleRenderer
                    {
                        Size = new Vector2(_size, _size),
                        Color = isDark
                            ? Color.White
                            : Color.Gray,
                        Layer = -1
                    });
            }
        }
        
        _initialized = true;
    }

    public void Update(in SystemUpdateContext context)
    {
        OnInitialized(context.World);

        foreach (var entity in context.World.Ecs.Queries.With<Transform2D>())
        {
            ref var transform = ref context.World.Ecs.Components.Get<Transform2D>(entity);

            if (_actor1 == entity)
            {
                var movement = _speed * context.DeltaTime * _dir1;
                transform.Position.X += movement;

                if (transform.Position.X > _max)
                    _dir1 = -1;

                if (transform.Position.X < _min)
                    _dir1 = 1;
            }

            if (_actor2 == entity)
            {
                transform.Position.Y += _speed * context.DeltaTime * _dir2;

                if (transform.Position.Y > _max)
                    _dir2 = -1;
                
                if (transform.Position.Y < _min)
                    _dir2 = 1;
            }
            
        }
    }
}