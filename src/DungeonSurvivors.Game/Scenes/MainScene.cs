using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Games.Scenes;
using DungeonSurvivors.Engine.Input;
using DungeonSurvivors.Engine.Raylib;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Entities;
using DungeonSurvivors.Game.Systems.Rendering.Debug;
using DungeonSurvivors.Game.Systems.Rendering.Entities;
using DungeonSurvivors.Game.Systems.Updates;
using DungeonSurvivors.Game.Systems.Updates.Collision;

namespace DungeonSurvivors.Game.Scenes;

public class MainScene : Scene
{
    private readonly World _world = new();
    private readonly List<IRenderSystem> _renderers = [];
    private readonly List<IUpdateSystem> _systems = [];
    private readonly IInput _input = new RaylibInput();

    protected override void OnLoad()
    {
        EntityFactory.CreatePlayer(_world, Vector2.Zero);

        // Shared collision state: filled by the update pipeline, read by the debug overlay.
        var collisions = new CollisionBuffer();
        var grid = new FlatSpatialGrid();

        RegisterSystem(new RectangleRenderSystem());
        RegisterSystem(new TransformRenderSystem());
        RegisterSystem(new VelocityRenderSystem());
        // Draws collider outlines + grid + contacts + HUD together.
        RegisterSystem(new CollisionDebugRenderSystem(collisions, grid));

        //Order matters
        RegisterSystem(new EnemySpawnSystem());
        //Direction calculation
        RegisterSystem(new EnemyTargetingSystem());

        // Translates input actions into the player's MoveInput2D; must precede MoveInputSystem.
        RegisterSystem(new PlayerInputSystem());
        RegisterSystem(new MoveInputSystem());
        RegisterSystem(new VelocitySystem());

        // Collision pipeline: detection fills the shared buffer + emits CollisionEvents,
        // resolution pushes the overlapping pairs apart. Both share one buffer instance.
        RegisterSystem(new CollisionDetectionSystem(collisions, grid));
        RegisterSystem(new CollisionResolutionSystem(collisions));

        // Make this frame's CollisionEvents visible. Everything registered below this
        // line can read world.Events<CollisionEvent>() and react to collisions.
        RegisterSystem(new CommitEventsSystem());
        // e.g. RegisterSystem(new PortalSystem());  // uses world.Match<PlayerTag, PortalTag>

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
        _input.NewFrame();
        var context = new UpdateContext(deltaTime, _input);

        foreach (var system in _systems)
            system.Update(_world, in context);

        base.Update(deltaTime);
    }

    private void RegisterSystem(IRenderSystem system) => _renderers.Add(system);
    private void RegisterSystem(IUpdateSystem system) => _systems.Add(system);
}
