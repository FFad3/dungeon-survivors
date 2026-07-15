namespace DungeonSurvivors.Engine.Rendering_OLD;

[Flags]
public enum RenderLayer : uint
{
    None = 0,

    World = 1 << 0,
    Characters = 1 << 1,
    Effects = 1 << 2,
    UI = 1 << 3,

    All = uint.MaxValue
}