namespace DungeonSurvivors.Engine.Rendering_OLD;

public sealed class DefaultRenderPipeline : IRenderPipeline
{
    public void Render(IRenderer renderer, RenderFrame frame)
    {
        foreach (var view in frame.Views)
            RenderView(renderer, frame, view);
    }


    private static void RenderView(IRenderer renderer, RenderFrame frame, RenderView view)
    {
        renderer.BeginViewport(view.Viewport);
        renderer.BeginCamera(view.Camera);

        foreach (var rectangle in frame.Rectangles)
        {
            renderer.DrawRectangle();
        }

        renderer.EndCamera();
        renderer.EndViewport();
    }
}