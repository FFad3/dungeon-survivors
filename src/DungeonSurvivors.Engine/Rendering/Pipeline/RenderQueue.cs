using System.Drawing;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Rendering.Pipeline;

internal sealed class RenderQueue : IRenderQueue
{
    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly List<RenderCommandRef> _commandRefs = [];

    private int _sequence;

    internal ReadOnlySpan<RenderCommandRef> CommandRefs
        => CollectionsMarshal.AsSpan(_commandRefs);

    public void DrawRectangle(in Rectangle2D rectangle, in Color color, int drawOrder = 0)
        => Add(new DrawRectangleCommand(rectangle, color), drawOrder);


    internal ref readonly TCommand Get<TCommand>(in RenderCommandRef commandReference)
        where TCommand : struct, IRenderCommand
    {
        if (commandReference.Type != typeof(TCommand))
            throw new InvalidOperationException(
                $"Command type '{commandReference.Type.Name}' does not match requested type '{typeof(TCommand).Name}'.");

        var buffer = GetBuffer<TCommand>()
                     ?? throw new InvalidOperationException(
                         $"Command buffer for '{typeof(TCommand).Name}' does not exist.");

        return ref buffer.Get(commandReference.Index);
    }

    internal void Sort()
        => _commandRefs.Sort();

    internal void Clear()
    {
        _sequence = 0;
        _commandRefs.Clear();

        foreach (var buffer in _commandBuffers.Values)
            buffer.Clear();
    }

    private void Add<TCommand>(in TCommand command, int drawOrder)
        where TCommand : struct, IRenderCommand
    {
        var buffer = GetOrCreateBuffer<TCommand>();
        var index = buffer.Count;

        buffer.Add(command);

        _commandRefs.Add(
            new RenderCommandRef(
                typeof(TCommand),
                index,
                drawOrder,
                _sequence++));
    }

    private RenderCommandBuffer<TCommand> GetOrCreateBuffer<TCommand>()
        where TCommand : struct, IRenderCommand
    {
        var buffer = GetBuffer<TCommand>();

        if (buffer is not null)
            return buffer;

        buffer = new RenderCommandBuffer<TCommand>();

        _commandBuffers.Add(typeof(TCommand), buffer);

        return buffer;
    }

    private RenderCommandBuffer<TCommand>? GetBuffer<TCommand>()
        where TCommand : struct, IRenderCommand
    {
        if (!_commandBuffers.TryGetValue(typeof(TCommand), out var untypedBuffer))
            return null;

        return (RenderCommandBuffer<TCommand>)untypedBuffer;
    }
}

internal sealed class RenderPipeline
{
    private readonly IWindow _window;
    private readonly IRenderer _renderer;
    private readonly IReadOnlyList<IRenderSystem> _systems;

    private readonly RenderQueue _queue;
    private readonly RenderExecutor _executor;
    private readonly List<RenderPass> _passes = [];

    internal RenderPipeline(
        IWindow window,
        IRenderer renderer,
        IReadOnlyList<IRenderSystem> systems)
    {
        _renderer = renderer;
        _systems = systems;
        _window = window;

        _queue = new RenderQueue();
        _executor = new RenderExecutor(renderer);
    }

    internal void RenderFrame(IWorldContext worldContext)
    {
        CollectCommands(worldContext);
        CollectPasses(worldContext);
        ExecutePasses();
    }

    private void CollectCommands(IWorldContext worldContext)
    {
        _queue.Clear();

        foreach (var system in _systems)
        {
            system.Collect(
                _queue,
                worldContext);
        }

        _queue.Sort();
    }

    private void CollectPasses(IWorldContext worldContext)
    {
        _passes.Clear();

        foreach (var entity in worldContext.Ecs.Queries
                     .With<Transform2D, Camera2DComponent>())
        {
            ref readonly var transform =
                ref worldContext.Ecs.Components
                    .Get<Transform2D>(entity);

            ref readonly var cameraComponent =
                ref worldContext.Ecs.Components
                    .Get<Camera2DComponent>(entity);

            if (cameraComponent.Disabled)
                continue;

            var viewport = ResolveViewport(
                entity,
                worldContext);

            var camera = new Camera2D(
                Offset: viewport.Center,
                Target: transform.Position,
                Rotation: cameraComponent.Rotation,
                Zoom: cameraComponent.Zoom);

            var renderView = new RenderView( viewport, camera);
            _passes.Add(new RenderPass( renderView, cameraComponent.RenderOrder));
        }

        _passes.Sort();
    }
    
    private Viewport ResolveViewport( Actor camera, IWorldContext worldContext)
    {
        var windowSize = _window.Size;

        if (!worldContext.Ecs.Components
                .Has<RelativeViewport>(camera))
        {
            return new Viewport(
                x: 0,
                y: 0,
                width: windowSize.Width,
                height: windowSize.Height);
        }

        ref readonly var relative = ref worldContext.Ecs.Components .Get<RelativeViewport>(camera);

        return ToAbsoluteViewport(
            relative,
            windowSize);
    }
    
    private static Viewport ToAbsoluteViewport(
        in RelativeViewport relative,
        in WindowSize windowSize)
    {
        var left = (int)MathF.Round(
            relative.X * windowSize.Width);

        var top = (int)MathF.Round(
            relative.Y * windowSize.Height);

        var right = (int)MathF.Round(
            (relative.X + relative.Width) *
            windowSize.Width);

        var bottom = (int)MathF.Round(
            (relative.Y + relative.Height) *
            windowSize.Height);

        return new Viewport(
            x: left,
            y: top,
            width: right - left,
            height: bottom - top);
    }

    private void ExecutePasses()
    {
        _renderer.BeginFrame();

        try
        {
            foreach (var pass in _passes)
                _executor.Execute(_queue, pass.View);
        }
        finally
        {
            _renderer.EndFrame();
        }
    }
}