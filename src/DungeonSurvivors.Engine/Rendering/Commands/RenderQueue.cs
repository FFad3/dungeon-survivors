using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Commands;

//TODO: think about render stop like array with 0 stop for commands in layer 0
internal sealed class RenderQueue : IRenderQueue
{
    private const int InitialCapacity = 1024;

    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly Dictionary<int, List<RenderCommandRef>> _commandsByLayer = new();
    
    private readonly List<List<RenderCommandRef>> _orderedLayers = new();
    private bool _layersDirty;

    // Systems write long runs of commands into the same layer, so remembering the
    // last one resolved turns the per-command lookup into an int compare.
    private int _lastLayer = int.MinValue;
    private List<RenderCommandRef>? _lastLayerCommands;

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
        for (var i = 0; i < _orderedLayers.Count; i++)
        {
            var commands = CollectionsMarshal.AsSpan(_orderedLayers[i]);

            for (var j = 0; j < commands.Length; j++)
                commands[j].Execute(renderer);
        }
    }

    internal List<RenderCommandRef> GetOrCreateLayer(int layer)
    {
        if (layer == _lastLayer)
            return _lastLayerCommands!;

        if (!_commandsByLayer.TryGetValue(layer, out var commandRefs))
        {
            commandRefs = new List<RenderCommandRef>(InitialCapacity);
            _commandsByLayer.Add(layer, commandRefs);
            _layersDirty = true;
        }

        // The list instances outlive Reset, so the memo stays valid between frames.
        _lastLayer = layer;
        _lastLayerCommands = commandRefs;

        return commandRefs;
    }

    private RenderCommandBuffer<TCommand> GetOrCreateBuffer<TCommand>() where TCommand : struct, IRenderCommand
    {
        if (_commandBuffers.TryGetValue(typeof(TCommand), out var untypedBuffer))
            return (RenderCommandBuffer<TCommand>)untypedBuffer;

        var buffer = new RenderCommandBuffer<TCommand>(InitialCapacity);

        _commandBuffers.Add(typeof(TCommand), buffer);

        return buffer;
    }

    internal void Prepare()
    {
        if (!_layersDirty)
            return;

        _orderedLayers.Clear();

        foreach (var layer in _commandsByLayer.OrderBy(pair => pair.Key))
            _orderedLayers.Add(layer.Value);

        _layersDirty = false;
    }
    
    internal void Reset()
    {
        foreach (var buffer in _commandBuffers.Values)
            buffer.Clear();

        foreach (var layer in _commandsByLayer.Values)
            layer.Clear();
    }
}
