using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Pipeline;

internal interface IRenderCommandBuffer
{
    void Clear();
}

internal sealed class RenderCommandBuffer<TCommand> : IRenderCommandBuffer
    where TCommand : struct, IRenderCommand
{
    private readonly List<TCommand> _commands = new();
    internal int Count => _commands.Count;

    internal void Add(in TCommand command) => _commands.Add(command);

    internal ref readonly TCommand Get(int index)
    {
        return ref CollectionsMarshal.AsSpan(_commands)[index];
    }

    public void Clear() => _commands.Clear();
}