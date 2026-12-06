using System.IO;

namespace RavenSDK.Source;

public abstract class Asset : ILoadable
{
    /// <summary>
    /// Name of the file
    /// </summary>
    public string AssetFileName { get; }
    
    /// <summary>
    /// Path to the file
    /// </summary>
    public string AssetPath { get; }


    public Asset(string path)
    {
        AssetFileName = Path.GetFileNameWithoutExtension(path);
        AssetPath = path;
    }

    public Asset(string path, string name)
    {
        AssetFileName = name;
        AssetPath = path;
    }
    

    public abstract void Load();
    public abstract void Unload();
    public abstract bool IsValid();
}