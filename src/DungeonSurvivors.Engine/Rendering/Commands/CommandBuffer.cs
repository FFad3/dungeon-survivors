namespace DungeonSurvivors.Engine.Rendering.Commands;

internal interface IRenderCommandBuffer
{
    void Clear();
    void Execute(int index, IRenderer renderer);
}

internal sealed class RenderCommandBuffer<TCommand> : IRenderCommandBuffer
    where TCommand : struct, IRenderCommand
{
    private readonly List<TCommand> _commands;
    internal int Count => _commands.Count;

    internal RenderCommandBuffer(int initialCapacity = 0)
    {
        _commands = new List<TCommand>(initialCapacity);
    }

    internal void Add(in TCommand command) => _commands.Add(command);

    public void Execute(int index, IRenderer renderer) => _commands[index].Execute(renderer);

    public void Clear() => _commands.Clear();
}
