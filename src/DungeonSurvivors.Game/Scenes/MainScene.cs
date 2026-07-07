using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Systems.Rendering;
using DungeonSurvivors.Game.Systems.Updates;

namespace DungeonSurvivors.Game.Scenes;

public class MainScene : Scene
{
    private readonly World _world = new();
    private readonly List<IRenderSystem> _renderers = [];
    private readonly List<IUpdateSystem> _systems = [];

    protected override void OnLoad()
    {
        _world.NewEntity()
            .With(new EnemyTag())
            .With(new MoveInput2D())
            .With(new Velocity2D())
            .With(new MoveSpeed()
            {
                Value = 200f
            })
            .With(new Transform2D()
            {
                Position = new Vector2(70, 0),
            })
            .With(new Rectangle2D
            {
                Size = new Vector2(64, 64),
                Color = Color.Red,
                Layer = 0
            });
        
        _world.NewEntity()
            .With(new EnemyTag())
            .With(new MoveInput2D())
            .With(new Velocity2D())
            .With(new MoveSpeed()
            {
                Value = 100f
            })
            .With(new Transform2D()
            {
                Position = new Vector2(0, 70),
            })
            .With(new Rectangle2D
            {
                Size = new Vector2(64, 64),
                Color = Color.Red,
                Layer = 0
            });

        
        _world.NewEntity()
            .With(new PlayerTag())
            .With(new MoveInput2D()
            {
                Direction = Vector2.UnitY
            })
            .With(new Velocity2D())
            .With(new MoveSpeed()
            {
                Value = 120f
            })
            .With(new Transform2D()
            {
                Position = new Vector2(0, 0),
            })
            .With(new Rectangle2D
            {
                Size = new Vector2(64, 64),
                Color = Color.Blue,
                Layer = 0
            });
        

        RegisterSystem(new RectangleRenderSystem());

        //Order matters
        RegisterSystem(new EnemyTargetingSystem());
        RegisterSystem(new MoveInputSystem());
        RegisterSystem(new VelocitySystem());

        base.OnLoad();
    }


    public override void BuildRenderFrame(IFrame frame)
    {
        foreach (var renderer in _renderers)
            renderer.BuildRenderFrame(_world, frame);

        base.BuildRenderFrame(frame);
    }

    public override void Update(float deltaTime)
    {
        Console.WriteLine(deltaTime);
        foreach (var system in _systems)
            system.Update(_world, deltaTime);

        base.Update(deltaTime);
    }

    private void RegisterSystem(IRenderSystem system) => _renderers.Add(system);
    private void RegisterSystem(IUpdateSystem system) => _systems.Add(system);
}
