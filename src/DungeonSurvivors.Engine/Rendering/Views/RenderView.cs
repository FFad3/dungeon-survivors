using DungeonSurvivors.Engine.Rendering.Cameras;

namespace DungeonSurvivors.Engine.Rendering.Views;

internal readonly struct RenderView : IComparable<RenderView>
{
    internal RenderView(
        in Camera2D camera,
        in Viewport viewport,
        int order)
    {
        Camera = camera;
        Viewport = viewport;
        Order = order;
    }

    internal Camera2D Camera { get; }

    internal Viewport Viewport { get; }
    internal int Order { get; }

    public int CompareTo(RenderView other)
        => Order.CompareTo(other.Order);
}