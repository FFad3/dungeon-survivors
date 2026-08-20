namespace DungeonSurvivors.Engine.Rendering.Commands;

internal readonly record struct RenderCommandRef(Type Type, int Index, int DrawOrder, int Sequence)
    : IComparable<RenderCommandRef>
{
    public int CompareTo(RenderCommandRef other)
    {
        var drawOrderComparison =
            DrawOrder.CompareTo(other.DrawOrder);

        if (drawOrderComparison != 0)
            return drawOrderComparison;

        return Sequence.CompareTo(other.Sequence);
    }
}