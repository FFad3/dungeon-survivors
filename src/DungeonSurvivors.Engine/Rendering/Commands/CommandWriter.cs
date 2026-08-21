namespace DungeonSurvivors.Engine.Rendering.Commands;

public readonly struct CommandWriter<T> where T : struct, IRenderCommand
{
    private readonly RenderCommandBuffer<T> _buffer;
    private readonly RenderQueue _queue;
    private readonly List<RenderCommandRef> _layer;

    internal CommandWriter(RenderQueue queue, RenderCommandBuffer<T> buffer)
    {
        _queue = queue;
        _buffer = buffer;
        _layer = _queue.GetOrCreateLayer(0);
    }

    public void Write(T command, int drawOrder = 0)
    {
        //var layer = _queue.GetOrCreateLayer(drawOrder);
        var commandRef = new RenderCommandRef(_buffer, _buffer.Count);
        _buffer.Add(command);
        _layer.Add(commandRef);
    }
}