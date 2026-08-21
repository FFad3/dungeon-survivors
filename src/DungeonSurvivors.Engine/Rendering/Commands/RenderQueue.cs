using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Commands;

//TODO: Check allocation think about render stop like array with 0 stop for commands in layer 0 
internal sealed class RenderQueue : IRenderQueue
{
    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly List<RenderCommandRef> _commandRefs = [];

    private int _sequence;

    internal ReadOnlySpan<RenderCommandRef> CommandRefs
        => CollectionsMarshal.AsSpan(_commandRefs);

    public void Enqueue<TCommand>(in TCommand command, int drawOrder = 0) where TCommand : struct, IRenderCommand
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
    
    internal void Execute(IRenderer renderer)
    {
        foreach (ref readonly var commandReference in CommandRefs)
        {
            var buffer = _commandBuffers[commandReference.Type];
            buffer.Execute(commandReference.Index, renderer);
        }
    }
    
    private RenderCommandBuffer<TCommand> GetOrCreateBuffer<TCommand>() where TCommand : struct, IRenderCommand
    {
        if (_commandBuffers.TryGetValue(typeof(TCommand), out var untypedBuffer))
            return (RenderCommandBuffer<TCommand>)untypedBuffer;
        
        var buffer = new RenderCommandBuffer<TCommand>();

        _commandBuffers.Add(typeof(TCommand), buffer);

        return buffer;
    }

    internal void Sort() => _commandRefs.Sort();
}
