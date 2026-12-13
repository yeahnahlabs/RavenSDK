using System.IO;

namespace RavenSDK.Source;

public abstract class Asset : ILoadable
{
    
    /// <summary>
    /// The ID of the asset
    /// </summary>
    public string ID { get; }
    /// <summary>
    /// Name of the file
    /// </summary>
    public string AssetFileName { get; }
    
    /// <summary>
    /// Path to the file
    /// </summary>
    public string AssetPath { get; }


    public Asset(string id, string path)
    {
        AssetFileName = Path.GetFileNameWithoutExtension(path);
        AssetPath = path;
        ID = id;
    }

    public Asset(string id, string path, string name)
    {
        AssetFileName = name;
        AssetPath = path;
        ID = id;
    }
    

    public abstract void Load();
    public abstract void Unload();
    public abstract bool IsValid();
}