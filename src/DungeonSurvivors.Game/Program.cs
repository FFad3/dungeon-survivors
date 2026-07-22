using System.Numerics;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using Color = System.Drawing.Color;

using var window = new RaylibWindow(new WindowSettings());
using var inputDevice = new RaylibInputDevice();
using var assets = new RaylibTextureAssetManager();
var renderer = new RaylibRenderer(assets);

var host = Engine.Create(window, renderer, inputDevice, assets, systems =>
{
    // Game logic (movement, which drives the animator) runs before the
    // animation system advances, so Playing is up to date for this frame.
    systems.Add(new ExampleSceneSystem(), UpdateStage.Update);
    systems.Add(new SpriteAnimationSystem(), UpdateStage.Update);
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
    private Actor _ranger;
    private readonly float _rangerSpeed = 60f;

    private void OnInitialized(in SystemUpdateContext context)
    {
        if (_initialized)
            return;

        var worldContext = context.World;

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

        // Load the baked ranger atlas and play its animation. The animation
        // system advances the animator and writes the current frame into the
        // SpriteRenderer each update.
        var rangerAtlas = context.Assets.Load<SpriteAtlas>("assets/textures/ranger.atlas.json");
        var rangerWalk = rangerAtlas.GetAnimation("default");

        // Start idle: the animator is paused and only plays while the ranger moves.
        var rangerAnimator = SpriteAnimator.Play(rangerWalk);
        rangerAnimator.Playing = false;

        _ranger = worldContext.Ecs.CreateActor()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new SpriteRenderer
            {
                Sprite = rangerWalk.Frames[0],
                Size = new Vector2(64f, 64f),
                Tint = Color.White,
                Layer = 1
            })
            .With(rangerAnimator)
            .Build();

        _initialized = true;
    }

    // Moves the ranger from keyboard input and gates its walk animation:
    // the animator only plays while there is movement, and snaps back to the
    // idle (first) frame the moment the ranger stops.
    private void UpdateRanger(in SystemUpdateContext context)
    {
        var ecs = context.World.Ecs;
        var keyboard = context.Input.Keyboard;

        var direction = Vector2.Zero;
        if (keyboard.IsKeyDown(Key.W) || keyboard.IsKeyDown(Key.Up)) direction.Y -= 1f;
        if (keyboard.IsKeyDown(Key.S) || keyboard.IsKeyDown(Key.Down)) direction.Y += 1f;
        if (keyboard.IsKeyDown(Key.A) || keyboard.IsKeyDown(Key.Left)) direction.X -= 1f;
        if (keyboard.IsKeyDown(Key.D) || keyboard.IsKeyDown(Key.Right)) direction.X += 1f;

        ref var transform = ref ecs.Components.Get<Transform2D>(_ranger);
        ref var animator = ref ecs.Components.Get<SpriteAnimator>(_ranger);

        var isMoving = direction != Vector2.Zero;
        if (isMoving)
        {
            transform.Position += Vector2.Normalize(direction) * _rangerSpeed * context.DeltaTime;
            animator.Playing = true;
        }
        else if (animator.Playing)
        {
            // Just stopped — freeze on the idle frame.
            animator.Playing = false;
            animator.FrameIndex = 0;
            animator.Elapsed = 0f;

            if (animator.Clip is not null)
            {
                ref var renderer = ref ecs.Components.Get<SpriteRenderer>(_ranger);
                renderer.Sprite = animator.Clip.Frames[0];
            }
        }
    }

    public void Update(in SystemUpdateContext context)
    {
        OnInitialized(in context);

        UpdateRanger(in context);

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