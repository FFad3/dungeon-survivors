namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderPipeline
{
    void Render(IRenderer renderer, RenderFrame frame);
}