namespace DungeonSurvivors.Engine.RenderingOld;

public readonly struct RenderCommandRef(Type type, int index, int layer, int sequence)
{
    public readonly Type Type = type;
    public readonly int Index = index;
    public readonly int Layer = layer;
    public readonly int Sequence = sequence;
}