namespace DungeonSurvivors.Engine.RenderingOld;

public readonly record struct TextureKey(string Key)
{
    public override string ToString() => Key;
}