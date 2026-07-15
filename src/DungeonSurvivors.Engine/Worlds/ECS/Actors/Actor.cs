using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Actor(int Id, int Generation)
{
    public override string ToString() => $"Entity({Id}:{Generation})";
    public static Actor None { get; } = new(int.MinValue, int.MinValue);
}
