using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Entity(int Id, int Generation)
{
    public override string ToString() => $"Entity({Id}:{Generation})";
    public static Entity None { get; } = new(int.MinValue, int.MinValue);
}
