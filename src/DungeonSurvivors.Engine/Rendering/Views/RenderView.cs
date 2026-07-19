using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering;

internal sealed class RenderView : IComparable<RenderView>
{
    internal RenderView(in RenderViewDescription description)
    {
        Description = description;
    }

    internal RenderViewDescription Description { get; }

    internal RenderQueue Queue { get; } = new();

    internal void Prepare() => Queue.Sort();

    public int CompareTo(RenderView? other)
        => other is null
            ? 1
            : Description.RenderOrder.CompareTo(other.Description.RenderOrder);
}