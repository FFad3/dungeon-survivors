using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderQueue
{
    void Enqueue<TCommand>(
        in TCommand command,
        int drawOrder = 0)
        where TCommand : struct, IRenderCommand;

    CommandWriter<T> GetWriter<T>() where T : struct, IRenderCommand;
}