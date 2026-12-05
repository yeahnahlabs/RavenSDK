namespace RavenSDK.Source;

public class Asset : ILoadable
{
    public string assetFileName { get; protected set; }
    public string AssetPath { get; protected set; }
    
    public virtual void Load()
    {
        
    }

    public virtual void Unload()
    {
        
    }
}