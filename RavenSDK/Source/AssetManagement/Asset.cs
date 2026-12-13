using System.IO;

namespace RavenSDK.Source;

public abstract class Asset : ILoadable
{
    /// <summary>
    /// Name of the file
    /// </summary>
    public string AssetFileName { get; }

    public MetaFile Meta { get; private set; }

    public Asset(string id, string path)
    {
        AssetFileName = Path.GetFileNameWithoutExtension(path);
        Meta = GenerateMetaFile();
    }

    public Asset(string id, string path, string name)
    {
        AssetFileName = name;
        Meta = GenerateMetaFile();
    }
    

    public abstract void Load();
    public abstract void Unload();
    public abstract bool IsValid();

    
    /// <summary>
    /// Generates (Reads/Writes) the meta file for this asset
    /// </summary>
    /// <param name="assetPath">The path to the asset</param>
    /// <returns>The meta file</returns>
    public virtual MetaFile GenerateMetaFile(string assetPath)
    {
        if (MetaFile.HasMetaFile(assetPath))
        {
            return MetaFile.FindMetaFile(assetPath);
        }

        Dictionary<string, object> defaultMeta = new Dictionary<string, object>
        {
            ["ID"] = System.Guid.NewGuid().ToString(),
            ["AssetPath"] = assetPath,
        };

        return new MetaFile(defaultMeta, true);
    }
}