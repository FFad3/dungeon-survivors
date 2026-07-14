namespace DungeonSurvivors.Engine.Assets;

public interface IAssetManager
{
    T Load<T>(string path) where T : class;
    void Unload<T>(T asset) where T : class;
}