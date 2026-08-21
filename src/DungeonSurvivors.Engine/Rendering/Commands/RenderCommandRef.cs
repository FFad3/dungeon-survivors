namespace DungeonSurvivors.Engine.Rendering.Commands;

internal readonly record struct RenderCommandRef(IRenderCommandBuffer Buffer, int Index)
{
    public void Execute(IRenderer renderer)
    {
        Buffer.Execute(Index, renderer);
    }
}