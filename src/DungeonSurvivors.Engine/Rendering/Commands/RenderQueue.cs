namespace DungeonSurvivors.Engine.Rendering.Commands;

//TODO: Check allocation think about render stop like array with 0 stop for commands in layer 0 
internal sealed class RenderQueue : IRenderQueue
{
    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly Dictionary<int, List<RenderCommandRef>> _commandsByLayer = new();
    private RenderCommandRef[][] _buckets = [];

    public void Enqueue<TCommand>(in TCommand command, int drawOrder = 0) where TCommand : struct, IRenderCommand
    {
        var buffer = GetOrCreateBuffer<TCommand>();
        var layer = GetOrCreateLayer(drawOrder);

        var commandRef = new RenderCommandRef(buffer, buffer.Count);
        buffer.Add(command);
        layer.Add(commandRef);
    }

    public CommandWriter<T> GetWriter<T>() where T : struct, IRenderCommand => new(this, GetOrCreateBuffer<T>());

    internal void Execute(IRenderer renderer)
    {
        for (int i = 0; i < _buckets.Length; i++)
        {
            var bucket = _buckets[i];
            for (int j = 0; j < bucket.Length; j++)
                bucket[j].Execute(renderer);
        }
    }

    internal List<RenderCommandRef> GetOrCreateLayer(int layer)
    {
        if (_commandsByLayer.TryGetValue(layer, out var commandRefs))
            return commandRefs;

        var items = new List<RenderCommandRef>();
        _commandsByLayer.Add(layer, items);

        return items;
    }

    private RenderCommandBuffer<TCommand> GetOrCreateBuffer<TCommand>() where TCommand : struct, IRenderCommand
    {
        if (_commandBuffers.TryGetValue(typeof(TCommand), out var untypedBuffer))
            return (RenderCommandBuffer<TCommand>)untypedBuffer;

        var buffer = new RenderCommandBuffer<TCommand>();

        _commandBuffers.Add(typeof(TCommand), buffer);

        return buffer;
    }

    internal void Prepare()
    {
        _buckets = _commandsByLayer.OrderBy(kvp => kvp.Key).Select(kvp => kvp.Value.ToArray()).ToArray();
    }
}