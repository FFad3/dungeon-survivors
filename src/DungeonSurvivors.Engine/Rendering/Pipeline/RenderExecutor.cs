using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering.Pipeline;

internal sealed class RenderExecutor
{
    private readonly IRenderer _renderer;

    //Maybe swap for command handlers
    private delegate void RenderCommandHandler(RenderQueue renderQueue, in RenderCommandRef commandReference);

    private readonly Dictionary<Type, RenderCommandHandler> _handlers;

    internal RenderExecutor(IRenderer renderer)
    {
        _renderer = renderer;
        _handlers = new Dictionary<Type, RenderCommandHandler>
        {
            [typeof(DrawRectangleCommand)] = ExecuteDrawRectangle
        };
    }

    internal void Execute(RenderQueue renderQueue, RenderView renderView)
    {
        _renderer.SetViewport(renderView.Viewport);


        if (!renderView.Camera.HasValue)
        {
            ExecuteCommands(renderQueue);
            return;
        }

        _renderer.BeginCamera(renderView.Camera.Value);
        
        try
        {
            ExecuteCommands(renderQueue);
        }
        finally
        {
            _renderer.EndCamera();
        }
    }

    private void ExecuteCommands(RenderQueue renderQueue)
    {
        foreach (ref readonly var commandReference in renderQueue.CommandRefs)
            ExecuteCommand(renderQueue, commandReference);
    }

    private void ExecuteCommand(RenderQueue renderQueue, in RenderCommandRef commandReference)
    {
        if (!_handlers.TryGetValue(commandReference.Type, out var handler))
            throw new InvalidOperationException($"Unsupported render command type '{commandReference.Type.Name}'.");


        handler(renderQueue, commandReference);
    }

    private void ExecuteDrawRectangle(RenderQueue renderQueue, in RenderCommandRef commandReference)
    {
        ref readonly var command = ref renderQueue.Get<DrawRectangleCommand>(commandReference);

        _renderer.DrawRectangle(command.Rectangle, command.Color);
    }
}