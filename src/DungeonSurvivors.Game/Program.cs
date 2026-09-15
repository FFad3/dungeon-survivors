using System.Numerics;
using DungeonSurvivors.Engine.Animation;
using DungeonSurvivors.Engine.Audio;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Platform.Raylib;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Primitives.Sprites;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Game;
using Color = System.Drawing.Color;

using var window = new RaylibWindow(new WindowSettings()
{
    Mode = WindowMode.Windowed
});
using var inputDevice = new RaylibInputDevice();
using var audioDevice = new RaylibAudioDevice();
using var assets = new RaylibAssetManager();

var renderer = new RaylibRenderer(assets);

var host = Engine.Create(window, renderer, inputDevice, assets, systems =>
{
    // Game logic (movement, which drives the animator) runs before the
    // animation system advances, so Playing is up to date for this frame.
    systems.Add(new MovementSystem(), UpdateStage.Update);
    systems.Add(new SpawningSystem(), UpdateStage.Update);
    systems.Add(new BallSystem(), UpdateStage.Update);
    // Collision runs last: it works on where everything actually ended up this frame.
    systems.Add(new CollisionSystem(), UpdateStage.Update);
    // systems.Add(new ExampleSceneSystem(), UpdateStage.Update);
    // systems.Add(new SpriteAnimationSystem(), UpdateStage.Update);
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

    // Footstep audio: one-shot per step, played on a fixed cadence while moving.
    private SoundHandle _footstep = SoundHandle.Invalid;
    private readonly float _footstepInterval = 0.3f;
    private float _footstepTimer;
    private bool _footstepAltFoot;

    private void OnInitialized(in SystemUpdateContext context)
    {
        if (_initialized)
            return;

        var world = context.GameWorld;

        _actor1 = world.CreateEntity()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(Camera2DComponent.Default)
            .With(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(
                    Vector2.Zero,
                    new Vector2(0.5f, 0.5f))
            })
            .With(new CircleRenderer()
            {
                Radius = _size / 2f,
                Color = Color.Red,
                Layer = 0
            })
            .With(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size / 2f, _size / 2f),
                Thickness = 3f,
                Color = Color.Blue,
                Layer = 0
            })
            .Build();


        _actor2 = world.CreateEntity()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(Camera2DComponent.Default)
            .With(new CameraOutputComponent
            {
                Viewport = new NormalizedViewport(
                    new Vector2(0.5f, 0f),
                    new Vector2(0.5f, 0.5f))
            })
            .With(new RectangleRenderer()
            {
                Size = new Vector2(_size, _size),
                Color = Color.Blue,
                Layer = 0
            })
            .With(new LineRenderer()
            {
                Start = new Vector2(0, 0),
                End = new Vector2(_size / 2f, _size / 2f),
                Thickness = 3f,
                Color = Color.Red,
                Layer = 0
            })
            .Build();


        world.CreateEntity()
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
                Viewport = NormalizedViewport.BottomHalf
            })
            .Build();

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
                    })
                    .Build();
            }
        }

        // Load the baked ranger-scout atlas. It carries directional clips
        // (Breathing_Idle / Running x east/north/south/west); UpdateRanger picks
        // the right one each frame from movement + facing.
        _rangerAtlas = context.Assets.Textures.LoadAtlas("assets/textures/ranger_scout.atlas.json");
        _footstep = context.Assets.Audio.LoadSound("assets/audio/footstep.wav");
        var idle = _rangerAtlas.GetAnimation($"Breathing_Idle_{_facing}");

        _ranger = world.CreateEntity()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(new SpriteRenderer
            {
                Sprite = idle.Frames[0],
                Size = new Vector2(88f, 88f),
                Tint = Color.White,
                Layer = 1
            })
            .With(SpriteAnimator.Play(idle))
            .Build();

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

        var ranger = context.GameWorld.GetRef(_ranger);
        ref var transform = ref ranger.Get<Transform2D>();
        ref var animator = ref ranger.Get<SpriteAnimator>();

        var isMoving = direction != Vector2.Zero;
        if (isMoving)
        {
            transform.Position += Vector2.Normalize(direction) * _rangerSpeed * context.DeltaTime;
            _facing = FacingFrom(direction);
        }

        UpdateFootsteps(in context, isMoving);

        // Only Running is gated on movement; idle plays its own breathing clip.
        var state = isMoving ? "Running" : "Breathing_Idle";
        animator.Switch(_rangerAtlas.GetAnimation($"{state}_{_facing}"));
    }

    // Plays a footstep one-shot the moment movement starts and then every
    // _footstepInterval while it continues; resets when stopped so the next
    // move steps immediately. Left/right feet alternate via a small pitch shift.
    private void UpdateFootsteps(in SystemUpdateContext context, bool isMoving)
    {
        if (!isMoving)
        {
            _footstepTimer = 0f;
            return;
        }

        _footstepTimer -= context.DeltaTime;
        if (_footstepTimer > 0f)
            return;

        var pitch = _footstepAltFoot ? 1.06f : 0.94f;
        _footstepAltFoot = !_footstepAltFoot;
        context.Assets.Audio.PlayOneShot(_footstep, volume: 0.6f, pitch: pitch);

        _footstepTimer = _footstepInterval;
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

        var dt = context.DeltaTime;
        context.GameWorld.Query()
            .ForEach((ReadOnlySpan<Entity> entities ,Span<Transform2D> transforms) =>
                {
                    for (int i = 0; i < entities.Length; i++)
                    {
                        var entity = entities[i];
                        ref var transform = ref transforms[i];
                        
                        if (_actor1 == entity)
                        {
                            var movement = _speed * dt * _dir1;
                            transform.Position.X += movement;

                            if (transform.Position.X > _max)
                                _dir1 = -1;

                            if (transform.Position.X < _min)
                                _dir1 = 1;
                        }

                        if (_actor2 == entity)
                        {
                            transform.Position.Y += _speed * dt * _dir2;

                            if (transform.Position.Y > _max)
                                _dir2 = -1;

                            if (transform.Position.Y < _min)
                                _dir2 = 1;
                        }
                    }
                    
                }
            );
    }
}