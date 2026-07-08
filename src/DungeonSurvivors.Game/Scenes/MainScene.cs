using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Entities;
using DungeonSurvivors.Game.Systems.Rendering.Debug;
using DungeonSurvivors.Game.Systems.Rendering.Entities;
using DungeonSurvivors.Game.Systems.Updates;

namespace DungeonSurvivors.Game.Scenes;

public class MainScene : Scene
{
    private readonly World _world = new();
    private readonly List<IRenderSystem> _renderers = [];
    private readonly List<IUpdateSystem> _systems = [];

    protected override void OnLoad()
    {
        EntityFactory.CreatePlayer(_world, Vector2.Zero);

        RegisterSystem(new RectangleRenderSystem());
        RegisterSystem(new ColliderRenderSystem());
        RegisterSystem(new TransformRenderSystem());
        RegisterSystem(new VelocityRenderSystem());

        //Order matters
        RegisterSystem(new EnemySpawnSystem());
        //Direction calculation
        RegisterSystem(new EnemyTargetingSystem());
        
        RegisterSystem(new MoveInputSystem());
        //RegisterSystem(new VelocitySystem());
        RegisterSystem(new CollisionSystem());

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
        foreach (var system in _systems)
            system.Update(_world, deltaTime);

        base.Update(deltaTime);
    }

    private void RegisterSystem(IRenderSystem system) => _renderers.Add(system);
    private void RegisterSystem(IUpdateSystem system) => _systems.Add(system);
}
