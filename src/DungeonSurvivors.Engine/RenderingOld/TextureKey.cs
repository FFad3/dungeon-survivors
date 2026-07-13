namespace DungeonSurvivors.Engine.Rendering;

public readonly record struct TextureKey(string Key)
{
    public override string ToString() => Key;
}