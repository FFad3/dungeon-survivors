using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Views;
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
    private const int MaxCount = 3000;
    private int _count = 0;
    private bool _initialized = false;
    public void Update(in SystemUpdateContext context)
    {
        if (!_initialized)
        {
            SpawnCamera(context.World);
            _initialized = true;
        }
        
        _current -= context.DeltaTime;
        if(_count >= MaxCount)
            return;
        
        // if (_current <= 0f)
        //     return;

        Spawn(context.World);

        _current = Tick;
        _count++;
    }

    private void SpawnCamera(World world)
    {
        world.CreateEntity()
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
            });
    }

    private void Spawn(World world)
    {
        var size = MinSize + Random.Shared.NextSingle() * (MaxSize - MinSize);
        var color = RandomColorWithAlpha();

        world.CreateEntity()
            .Set(new CircleRenderer()
            {
                Radius = size,
                Color = color,
                Layer = 3
            })
            .Set(new Transform2D
            {
                Position = new Vector2(0f, 0f)
            })
            .Set(new Velocity2D()
            {
                Value = new Vector2(Random.Shared.Next(-90, 90), Random.Shared.Next(-90, 90))
            })
            .Set(new BallTag());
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