namespace DungeonSurvivors.Engine.Rendering.Commands;

public readonly struct CommandWriter<T> where T : struct, IRenderCommand
{
    private readonly RenderCommandBuffer<T> _buffer;
    private readonly RenderQueue _queue;

    internal CommandWriter(RenderQueue queue, RenderCommandBuffer<T> buffer)
    {
        _queue = queue;
        _buffer = buffer;
    }

    public void Write(in T command, int drawOrder = 0)
    {
        var layer = _queue.GetOrCreateLayer(drawOrder);

        var commandRef = new RenderCommandRef(_buffer, _buffer.Count);
        _buffer.Add(command);
        layer.Add(commandRef);
    }
}
