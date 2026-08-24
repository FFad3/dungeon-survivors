using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Commands;

//TODO: think about render stop like array with 0 stop for commands in layer 0
internal sealed class RenderQueue : IRenderQueue
{
    // Buffers and layer lists live for the whole run and are only cleared between
    // frames, so their capacity is reused instead of regrown from zero.
    private const int InitialCapacity = 1024;

    private readonly Dictionary<Type, IRenderCommandBuffer> _commandBuffers = [];
    private readonly Dictionary<int, List<RenderCommandRef>> _commandsByLayer = new();

    // Layer lists in draw order. Holds the same list instances as _commandsByLayer,
    // so clearing those is reflected here; only rebuilt when a new layer appears.
    private readonly List<List<RenderCommandRef>> _orderedLayers = new();
    private bool _layersDirty;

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
        if (_commandsByLayer.TryGetValue(layer, out var commandRefs))
            return commandRefs;

        var items = new List<RenderCommandRef>(InitialCapacity);
        _commandsByLayer.Add(layer, items);
        _layersDirty = true;

        return items;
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
        // Layer set is stable after the first frames, so the ordering survives
        // untouched instead of being rebuilt every frame.
        if (!_layersDirty)
            return;

        _orderedLayers.Clear();

        foreach (var layer in _commandsByLayer.OrderBy(pair => pair.Key))
            _orderedLayers.Add(layer.Value);

        _layersDirty = false;
    }

    /// <summary>
    /// Empties the queue for the next frame, keeping every buffer and its
    /// allocated capacity.
    /// </summary>
    internal void Reset()
    {
        foreach (var buffer in _commandBuffers.Values)
            buffer.Clear();

        foreach (var layer in _commandsByLayer.Values)
            layer.Clear();
    }
}
