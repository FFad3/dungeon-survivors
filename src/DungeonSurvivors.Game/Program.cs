using System.Numerics;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Lifetimes;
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
using DungeonSurvivors.Engine.Tiles;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Game;
using DungeonSurvivors.Game.Combat;
using DungeonSurvivors.Game.Enemies;
using DungeonSurvivors.Game.Player;
using Color = System.Drawing.Color;

using var window = new RaylibWindow(new WindowSettings
{
    Title = "Dungeon Survivors — combat demo",
    Info = new WindowInfo(1600, 900),
    Mode = WindowMode.Windowed,
});
using var inputDevice = new RaylibInputDevice();
using var assets = new RaylibTextureAssetManager();
var renderer = new RaylibRenderer(assets);

var host = Engine.Create(window, renderer, inputDevice, assets, systems =>
{
    // Update — decisions. Order is the whole contract here: the timers refresh
    // before anything reads them, input and AI raise attack requests, the state
    // machine consumes them in the same frame, and hits resolve afterwards.
    systems.Add(new CombatDemoSystem(), UpdateStage.Update, order: -100);
    systems.Add(new CombatTimersSystem(), UpdateStage.Update, order: 0);
    systems.Add(new PlayerInputSystem(), UpdateStage.Update, order: 10);
    systems.Add(new EnemyAiSystem(), UpdateStage.Update, order: 20);
    systems.Add(new AttackSystem(), UpdateStage.Update, order: 30);
    systems.Add(new AttackHitSystem(), UpdateStage.Update, order: 40);
    systems.Add(new LifetimeSystem(), UpdateStage.Update, order: 50);

    // Visuals follow the simulation: the character system picks the clip or still
    // from combat state, then the animation system advances whatever it set.
    systems.Add(new CharacterAnimationSystem(), UpdateStage.Update, order: 60);
    systems.Add(new SpriteAnimationSystem(), UpdateStage.Update, order: 61);

    // FixedUpdate — physics on its own clock, so a frame spike cannot change how
    // far a knockback carries.
    systems.Add(new RigidBodyIntegrationSystem(), UpdateStage.FixedUpdate, order: 0);
    systems.Add(new CollisionSystem(), UpdateStage.FixedUpdate, order: 10);
    // The dungeon's walls are not entities, so they cannot go through the solver;
    // this is the pass that keeps bodies out of solid tiles. It replaces the
    // invisible window-sized box the arena demo used to be bounded by.
    systems.Add(new TileCollisionSystem(), UpdateStage.FixedUpdate, order: 20);

    // LateUpdate — consequences. Death is resolved once everything has had its
    // say, and the camera moves after whatever it is following.
    systems.Add(new DeathSystem(), UpdateStage.LateUpdate, order: 0);
    systems.Add(new CameraFollowSystem(), UpdateStage.LateUpdate, order: 10);

    // After the camera has moved, so the bounds the tile renderer culls against
    // describe the frame about to be drawn rather than the previous one.
    systems.Add(new CameraBoundsSystem(), UpdateStage.LateUpdate, order: 20);
}, rendering =>
{
    // Under everything: the floor is drawn at a negative layer, characters at 10.
    rendering.Add(new TileMapRenderSystem());
    rendering.Add(new CombatDebugRenderSystem());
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
