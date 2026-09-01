using System.Numerics;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Game;
using Color = System.Drawing.Color;

using var window = new RaylibWindow(new WindowSettings
{
    Title = "Dungeon Survivors — collision demo",
    Info = new WindowInfo(1600, 900),
    Mode = WindowMode.Windowed,
});
using var inputDevice = new RaylibInputDevice();
using var assets = new RaylibTextureAssetManager();
var renderer = new RaylibRenderer(assets);

// One instance, two stages: FixedUpdate solves the contacts, the render pass
// draws them.
var collisions = new CollisionSystem();

var host = Engine.Create(window, renderer, inputDevice, assets, systems =>
{
    systems.Add(new CollisionDemoSystem(), UpdateStage.Update);

    // Physics runs on the fixed clock. The solver is tuned for one step size, so
    // a frame spike must not be allowed to change how deep bodies interpenetrate.
    // Order matters: advance, untangle, then put strays back inside the arena.
    systems.Add(new RigidBodyIntegrationSystem(), UpdateStage.FixedUpdate, order: 0);
    systems.Add(collisions, UpdateStage.FixedUpdate, order: 10);
    systems.Add(new ArenaBoundsSystem(), UpdateStage.FixedUpdate, order: 20);

    // Reads contacts off the event stream, knowing nothing about the solver.
    systems.Add(new ContactReportSystem(), UpdateStage.LateUpdate);

    // 200k rendering stress test — needs CollisionDemoSystem commented out first,
    // and those entities must never get a CircleCollider.
    // systems.Add(new SpawningSystem(), UpdateStage.Update);
    // systems.Add(new MovementSystem(), UpdateStage.Update);
    // systems.Add(new BallSystem(), UpdateStage.Update);
}, rendering =>
{
    rendering.Add(new CollisionDebugRenderSystem(collisions));
});
host.Run();


public sealed class ExampleSceneSystem : ISystem
{
    private bool _initialized;

    private float _size = 70f;
    private float _max = 100f;
    private float _min = -100f;
    private float _dir1 = 1;
    private float _dir2 = -1;
    private float _speed = 10f;

    private Entity _actor1;
    private Entity _actor2;
    private Entity _ranger;
    private SpriteAtlas _rangerAtlas = null!;
    private string _facing = "south";
    private readonly float _rangerSpeed = 60f;

    private void OnInitialized(in SystemUpdateContext context)
    {
        if (_initialized)
            return;

        var world = context.World;

        _actor1 = world.CreateEntity()
            .Set(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .Set(Camera2DComponent.Default)
            .Set(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(
                    Vector2.Zero,
                    new Vector2(0.5f, 0.5f))
            })
            .Set(new CircleRenderer()
            {
                Radius = _size/2f,
                Color = Color.Red,
                Layer = 0
            })
            .Set(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size/2f, _size/2f),
                Thickness = 3f,
                Color = Color.Blue,
                Layer = 0
            })
            .Entity;


        _actor2 = world.CreateEntity()
            .Set(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .Set(Camera2DComponent.Default)
            .Set(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(
                    new Vector2(0.5f, 0f),
                    new Vector2(0.5f, 0.5f))
            })
            .Set(new RectangleRenderer()
            {
                Size = new Vector2(_size, _size),
                Color = Color.Blue,
                Layer = 0
            })
            .Set(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size / 2f, _size / 2f),
                Thickness = 3f,
                Color = Color.Red,
                Layer = 0
            }).Entity;


        world.CreateEntity()
            .Set(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .Set(new Camera2DComponent()
            {
                Zoom = 1.5f
            })
            .Set(new CameraOutputComponent
            {
                Viewport = NormalizedViewport.BottomHalf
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

                world.CreateEntity()
                    .Set(new Transform2D
                    {
                        Position = position
                    })
                    .Set(new RectangleRenderer
                    {
                        Size = new Vector2(_size, _size),
                        Color = isDark
                            ? Color.White
                            : Color.Gray,
                        Layer = -1
                    });
            }
        }

        // Load the baked ranger-scout atlas. It carries directional clips
        // (Breathing_Idle / Running x east/north/south/west); UpdateRanger picks
        // the right one each frame from movement + facing.
        _rangerAtlas = context.Assets.Load<SpriteAtlas>("assets/textures/ranger_scout.atlas.json");
        var idle = _rangerAtlas.GetAnimation($"Breathing_Idle_{_facing}");

        _ranger = world.CreateEntity()
            .Set(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .Set(new SpriteRenderer
            {
                Sprite = idle.Frames[0],
                Size = new Vector2(88f, 88f),
                Tint = Color.White,
                Layer = 1
            })
            .Set(SpriteAnimator.Play(idle)).Entity;

        _initialized = true;
    }

    // Moves the ranger from keyboard input and drives its animation: the facing
    // follows the movement direction, and the clip switches between Running
    // (while moving) and Breathing_Idle (while stopped) for that facing.
    private void UpdateRanger(in SystemUpdateContext context)
    {
        var keyboard = context.Input.Keyboard;

        var direction = Vector2.Zero;
        if (keyboard.IsKeyDown(Key.W) || keyboard.IsKeyDown(Key.Up)) direction.Y -= 1f;
        if (keyboard.IsKeyDown(Key.S) || keyboard.IsKeyDown(Key.Down)) direction.Y += 1f;
        if (keyboard.IsKeyDown(Key.A) || keyboard.IsKeyDown(Key.Left)) direction.X -= 1f;
        if (keyboard.IsKeyDown(Key.D) || keyboard.IsKeyDown(Key.Right)) direction.X += 1f;

        var ranger = context.World.GetRef(_ranger);
        ref var transform = ref ranger.Get<Transform2D>();
        ref var animator = ref ranger.Get<SpriteAnimator>();

        var isMoving = direction != Vector2.Zero;
        if (isMoving)
        {
            transform.Position += Vector2.Normalize(direction) * _rangerSpeed * context.DeltaTime;
            _facing = FacingFrom(direction);
        }

        // Only Running is gated on movement; idle plays its own breathing clip.
        var state = isMoving ? "Running" : "Breathing_Idle";
        animator.Switch(_rangerAtlas.GetAnimation($"{state}_{_facing}"));
    }

    // Snaps a movement vector to one of the four baked facings. Screen space:
    // north is up (-Y), south is down (+Y).
    private static string FacingFrom(Vector2 direction)
    {
        if (MathF.Abs(direction.X) >= MathF.Abs(direction.Y))
            return direction.X >= 0f ? "east" : "west";

        return direction.Y >= 0f ? "south" : "north";
    }

    public void Update(in SystemUpdateContext context)
    {
        OnInitialized(in context);

        UpdateRanger(in context);

        foreach (var entityRef in context.World.Query().With<Transform2D>())
        {
            ref var transform = ref entityRef.Get<Transform2D>();

            if (_actor1 == entityRef.Entity)
            {
                var movement = _speed * context.DeltaTime * _dir1;
                transform.Position.X += movement;

                if (transform.Position.X > _max)
                    _dir1 = -1;

                if (transform.Position.X < _min)
                    _dir1 = 1;
            }

            if (_actor2 == entityRef.Entity)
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