using System.Drawing;

namespace DungeonSurvivors.Engine.Raylib;

public static class RaylibColorMapper
{
    public static Raylib_cs.Color ToRaylibColor(this Color color)
        => new(
            color.R,
            color.G,
            color.B,
            color.A);
}