using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Actors;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Actor(int Id, int Generation)
{
    public override string ToString() => $"Actor({Id}:{Generation})";
}