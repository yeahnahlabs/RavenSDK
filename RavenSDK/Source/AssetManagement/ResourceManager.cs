using System.Collections.Generic;
using System.ComponentModel;
using RavenSDK.Debug;
using RavenSDK;


namespace RavenSDK.Source;


public class ResourceManager : Singleton<ResourceManager>
{
    private Dictionary<string, List<ILoadable>> assets = new Dictionary<string, List<ILoadable>>();
    private List<ShaderAsset> compiledShaders = new List<ShaderAsset>();
    private List<FontAsset> fonts = new List<FontAsset>();

    public static string AssetsPath { get; } = "Assets/";
    public readonly static bool LOG_WHEN_LOADED = true;

    public event System.Action resourcesLoaded;
    public event System.Action<FontAsset> fontLoaded;
    
    
    // ID's that have already been used
    private static HashSet<string> usedIds = new HashSet<string>();

    public enum AssetTypeEnum
    {
        Mesh,
        Audio,
        Script,
        Sprite,
        Shader,
        Font,
        Material,
        Level,
        Meta,
        RavenML
    }

    public readonly static Dictionary<string, AssetTypeEnum> ASSET_EXTENSIONS = new Dictionary<string, AssetTypeEnum>()
    {
        [".fbx"] = AssetTypeEnum.Mesh,
        [".obj"] = AssetTypeEnum.Mesh,
        [".mp4"] = AssetTypeEnum.Audio,
        [".wav"] = AssetTypeEnum.Audio,
        [".png"] = AssetTypeEnum.Sprite,
        [".tga"] = AssetTypeEnum.Sprite,
        [".psd"] = AssetTypeEnum.Sprite,
        [".vs"] = AssetTypeEnum.Shader,
        [".cs"] = AssetTypeEnum.Script,
        [".styx"] = AssetTypeEnum.Script,
        [".mat"] = AssetTypeEnum.Material,
        [".lvl"] = AssetTypeEnum.Level,
        [".otf"] = AssetTypeEnum.Font,
        [".ttf"] =  AssetTypeEnum.Font,
        [".meta"] = AssetTypeEnum.Meta,
        [".rml"] = AssetTypeEnum.RavenML,
        [".lvl"] = AssetTypeEnum.Level,
    };

    public ResourceManager()
    {
        Engine engine = Engine.Instance;
        if (engine != null)
            engine.exiting += UnloadAllAssets;
    }

    public void LoadAssetsAtPath(string startingPath)
    {
        if (!Directory.Exists(startingPath))
        {
            Directory.CreateDirectory(startingPath);
            Logger.Log(this, "Created assets folder", Logger.LogTypeEnum.Info);
            resourcesLoaded?.Invoke();
            return;
        }

        List<string> dirsToCheck = new List<string>()
        {
            startingPath
        };

        List<string> dirsChecked = new List<string>();

        while (dirsToCheck.Count > 0)
        {
            // List of all the loadables have loaded
            List<ILoadable> directoryAssets = new List<ILoadable>();
            string currentDir = dirsToCheck[0];
            
            // Gets all the directories inside the current directory
            string[] dirsIn = Directory.GetDirectories(currentDir);
            
            // Make sure that the directory hasn't been checked already
            // If it hasn't than add it to the 'ToCheck'
            foreach(string dirName in dirsIn)
            {
                if(!dirsChecked.Contains(dirName) && !dirsToCheck.Contains(dirName))
                    dirsToCheck.Add(dirName);
            }
            
            
            // Get all the files inside the current directory
            string[] filesIn = Directory.GetFiles(currentDir);
            
            // Loop through each of the files and if they're
            // an asset then load the relevant asset
            foreach(string filePath in filesIn)
            {
                if (ASSET_EXTENSIONS.ContainsKey(Path.GetExtension(filePath)))
                {
                    Asset? target = LoadAsset(filePath);
                    if (target != null && target.IsValid())
                    {
                        if(LOG_WHEN_LOADED)
                            Logger.Log(this, $"Asset [{target.AssetFileName}] loaded successfully",  Logger.LogTypeEnum.Success);
                        directoryAssets.Add(target);
                    }
                }
            }
            
            // Adds the directory to the asset dictionary
            assets.Add(currentDir, directoryAssets);
            // Add the current directory to the checked
            dirsChecked.Add(currentDir);
            // Remove the current directory as it's been 
            // checked now
            dirsToCheck.RemoveAt(0);
        }


        resourcesLoaded?.Invoke();
    }

    /// <summary>
    /// Gets the asset with the given name
    /// </summary>
    /// <param name="assetName">Name of the asset</param>
    /// <typeparam name="T">The type of asset to return</typeparam>
    /// <returns>The first game object with the name</returns>
    public T? GetAsset<T>(string assetName) where T : Asset
    {
        foreach(string dir in assets.Keys)
        {
            foreach(ILoadable asset in assets[dir])
            {
                if (asset is T target && target.AssetFileName == assetName)
                    return target;
            }
        }

        return null;
    }

    
    /// <summary>
    /// Gets the asset in the asset dirs
    /// </summary>
    /// <param name="dir">The name of the directory</param>
    /// <param name="assetName">Name of the asset to locate</param>
    /// <typeparam name="T">The type of asset to return</typeparam>
    /// <returns>The asset with the given name</returns>
    public T? GetAsset<T>(string dir, string assetName) where T : Asset
    {
        if (!assets.ContainsKey(dir))
            return null;

        List<ILoadable> dirAssets = assets[dir];
        return dirAssets.FirstOrDefault(i => i is T target && target.AssetFileName == assetName) as T;
    }

    /// <summary>
    /// Gets all of the assets that have loaded
    /// </summary>
    /// <returns>List of every loaded asset</returns>
    public List<Asset> GetAllAssets()
    {
        // List of all the assets
        List<Asset> result = new List<Asset>();
        foreach(var dir in assets.Keys)
        {
            foreach(var asset in assets[dir])
            {
                if (asset is not Asset)
                    continue;

                result.Add((Asset)asset);
            }
        }

        return result;
    }

    public HashSet<ILoadable> GetAllLoadables()
    {
        HashSet<ILoadable> loadables = new HashSet<ILoadable>();
        foreach(var dir in assets.Keys)
        {
            foreach(var loadable in assets[dir])
            {
                loadables.Add(loadable);
            }
        }

        return loadables;
    }

    /// <summary>
    /// Handles loading a new asset
    /// </summary>
    /// <param name="assetPath">The path to the asset</param>
    /// <returns>The loaded asset</returns>
    private Asset? LoadAsset(string assetPath)
    {
        AssetTypeEnum assetType = ASSET_EXTENSIONS[Path.GetExtension(assetPath)];
        switch(assetType)
        {
            case AssetTypeEnum.Mesh:
                MeshAsset meshAsset = new MeshAsset(assetPath);
                meshAsset.Load();
                if (meshAsset.IsValid())
                    return meshAsset;
                break;
            case AssetTypeEnum.Shader:
                ShaderAsset shader = new ShaderAsset(assetPath);
                shader.Load();
                if (shader.IsValid())
                {
                    compiledShaders.Add(shader);
                    return shader;
                }
                break;
            case AssetTypeEnum.Font:
                FontAsset fontAsset = new FontAsset(assetPath);
                fontAsset.Load();
                if (fontAsset.IsValid())
                {
                    fonts.Add(fontAsset);
                    fontLoaded?.Invoke(fontAsset);
                    return fontAsset;
                }
                break;
        }


        return null;
    }

    public void UnloadAllAssets()
    {
        HashSet<ILoadable> loadables = GetAllLoadables();
        if (loadables.Count > 0)
        {
            foreach(var loadable in loadables)
            {
                if (loadable != null)
                    loadable.Unload();
            }
        }

        assets.Clear();
        compiledShaders.Clear();
        fonts.Clear();
    }

    
    /// <summary>
    /// Generates the ID for an asset
    /// </summary>
    /// <returns>The assets ID</returns>
    private string GenerateID()
    {
        while (true)
        {
            string target = System.Guid.NewGuid().ToString();
            if (usedIds.Contains(target))
                continue;

            return target;
        }

        return "";
    }

    /// <summary>
    /// Gets a list of all the assets of the given type
    /// </summary>
    /// <typeparam name="T">Type of asset to get</typeparam>
    /// <returns>List of the assets, of the given type</returns>
    public List<T> GetAssets<T>() where T : Asset
    {
        List<T> result = new List<T>();
        if (assets != null && assets.Count > 0)
        {
            foreach(ILoadable asset in assets.Values)
            {
                if(asset is T target)
                    result.Add(target);
            }
        }

        return result;
    }

    public FontAsset GetFont(string assetName)
        => fonts.FirstOrDefault(i => i.AssetFileName == assetName);
}

