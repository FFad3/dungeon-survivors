using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Game;

public sealed class SpawningSystem : ISystem
{
    private const float Tick = 200f;
    private const float MinSize = 5f;
    private const float MaxSize = 5f;
    private float _current = Tick;
    private const int MaxCount = 500;
    private Vector2 _spread;
    private int _count = 0;
    private bool _initialized = false;

    public void Update(in SystemUpdateContext context)
    {
        if (_initialized)
            return;

        SpawnCamera(context.GameWorld);

        _spread = new Vector2(context.WindowInfo.Width, context.WindowInfo.Height) * 0.5f;

        for (int i = 0; i < MaxCount; i++)
        {
            Spawn(context.GameWorld);
        }

        _initialized = true;


        // if(_count >= MaxCount)
        //     return;
        //
        // Spawn(context.World);
        //
        // _count ++;
        //
        // if(_count % 100 == 0)
        //     Console.WriteLine(_count);
    }

    private void SpawnCamera(GameWorld gameWorld)
    {
        var e = gameWorld.CreateEntity()
            .With(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .With(Camera2DComponent.Default)
            .With(CameraOutputComponent.Default)
            .Build();
    }

    private void Spawn(GameWorld gameWorld)
    {
        var size = MinSize + Random.Shared.NextSingle() * (MaxSize - MinSize);
        var color = RandomColorWithAlpha();

        var e = gameWorld.CreateEntity()
            .With(new RectangleRenderer()
            {
                Size = new Vector2(size),
                Color = color,
                Layer = 3
            })
            .With(new Transform2D
            {
                Position = new Vector2(
                    Random.Shared.NextSingle() * 2f * _spread.X - _spread.X,
                    Random.Shared.NextSingle() * 2f * _spread.Y - _spread.Y)
            })
            .With(new Velocity2D()
            {
                Value = new Vector2(Random.Shared.Next(-90, 90), Random.Shared.Next(-90, 90))
            })
            .With(new Collider2D
            {
                Radius = size * 0.5f
            })
            .With(new BallTag())
            .Build();
    }

    static Color RandomColorWithAlpha()
    {
        return Color.FromArgb(
            alpha: Random.Shared.Next(256),
            red: Random.Shared.Next(256),
            green: Random.Shared.Next(256),
            blue: Random.Shared.Next(256));
    }
}