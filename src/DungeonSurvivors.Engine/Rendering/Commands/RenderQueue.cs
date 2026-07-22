using System.Drawing;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Pipeline;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Rendering.Commands;

internal sealed class RenderQueue : IRenderQueue
{
    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly List<RenderCommandRef> _commandRefs = [];

    private int _sequence;

    internal ReadOnlySpan<RenderCommandRef> CommandRefs
        => CollectionsMarshal.AsSpan(_commandRefs);

    public void DrawRectangle(in Rectangle2D rectangle, in Color color, int drawOrder = 0)
        => Add(new DrawRectangleCommand(rectangle, color), drawOrder);

    public void DrawCircle(in Circle2D circle, in Color color, int drawOrder = 0)
        => Add(new DrawCircleCommand(circle, color), drawOrder);

    public void DrawLine(in Line2D line, float thickness, in Color color, int drawOrder = 0)
        => Add(new DrawLineCommand(line, thickness,color), drawOrder);

    public void DrawSprite(
        in TextureHandle texture,
        in Rectangle2D source,
        in Rectangle2D destination,
        in Color tint,
        int drawOrder = 0)
        => Add(new DrawSpriteCommand(texture, source, destination, tint), drawOrder);


    internal ref readonly TCommand Get<TCommand>(in RenderCommandRef commandReference) where TCommand : struct, IRenderCommand
    {
        if (commandReference.Type != typeof(TCommand))
            throw new InvalidOperationException($"Command type '{commandReference.Type.Name}' does not match requested type '{typeof(TCommand).Name}'.");

        var buffer = GetBuffer<TCommand>()
                     ?? throw new InvalidOperationException($"Command buffer for '{typeof(TCommand).Name}' does not exist.");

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