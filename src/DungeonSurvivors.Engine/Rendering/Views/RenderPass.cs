namespace DungeonSurvivors.Engine.Rendering.Views;

internal readonly record struct RenderPass(
    RenderView View,
    int RenderOrder)
    : IComparable<RenderPass>
{
    public int CompareTo(RenderPass other) => RenderOrder.CompareTo(other.RenderOrder);
}