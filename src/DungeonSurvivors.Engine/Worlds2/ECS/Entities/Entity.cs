using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Entities;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Entity(EntityId Id, int Generation)
{
    public override string ToString() => $"{Id}:{Generation}";
    public static Entity New(EntityId id) => new(id, 0);
}

[StructLayout(LayoutKind.Sequential)]
public readonly record struct EntityId(int Value)
{
    public override string ToString() => $"{Value}";
    public static EntityId From(int value) => new(value);
}