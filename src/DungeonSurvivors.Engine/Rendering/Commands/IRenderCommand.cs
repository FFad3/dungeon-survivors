namespace DungeonSurvivors.Engine.Rendering.Commands;

public interface IRenderCommand
{
    void Execute(IRenderer renderer);
}