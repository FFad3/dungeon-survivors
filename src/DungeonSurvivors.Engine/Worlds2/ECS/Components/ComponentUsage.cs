namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

[Flags]
public enum ComponentUsage
{
    None = 0, //Not specified usage
    Save = 1 << 0, //Will pe persisted in file
}