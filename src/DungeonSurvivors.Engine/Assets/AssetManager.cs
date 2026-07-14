namespace DungeonSurvivors.Engine.Assets;

public class AssetManager : IAssetManager
{
    public T Load<T>(string path) where T : class
    {
        throw new NotImplementedException();
    }

    public void Unload<T>(T asset) where T : class
    {
        throw new NotImplementedException();
    }
}