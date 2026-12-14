using System.Collections.Generic;
using System.IO;
using System.Numerics;
using RavenSDK.Debug;


namespace RavenSDK.Source;


public class MetaFile
{
    public string? Id => data.Count > 0 ? data["ID"].ToString() : "";
    public string? AssetPath => data.Count > 0 ? data["AssetPath"]?.ToString() : "";

    private Dictionary<string, object> data = new Dictionary<string, object>();
    

    public MetaFile(string filePath)
    {
        AddData("ID", System.Guid.NewGuid().ToString());
        AddData("AssetPath", filePath);
    }

    public MetaFile(string id, string assetPath)
    {
        AddData("ID", id);
        AddData("AssetPath", assetPath);
    }

    public MetaFile(Dictionary<string, object> metaData, bool writeToFile = false)
    {
        data = metaData;
        if (writeToFile)
            WriteToFile();
    }

    public void AddData(string key, object value, bool writeToFile = true)
    {
        if (data.ContainsKey(key))
        {
            Logger.Log($"Duplicate key: {key}", Logger.LogTypeEnum.Error);
            return;
        }


        data.Add(key, value);
        if (writeToFile)
            WriteToFile();
    }

    /// <summary>
    /// Changes the value of the given key
    /// </summary>
    /// <param name="key">The key of the value</param>
    /// <param name="value">The updated value</param>
    /// <param name="writeToFile">True to write the changes to file</param>
    public void ChangeKeyValue(string key, object value, bool writeToFile = true)
    {
        if (!data.ContainsKey(key))
        {
            Logger.Log(this, $"Key {key} doesn't exist", Logger.LogTypeEnum.Warning);
            return;
        }

        data[key] = value;
        if (writeToFile)
            WriteToFile();
    }

    public void RemoveData(string key, bool writeToFile = true)
    {
        if (!data.ContainsKey(key))
        {
            Logger.Log(this, $"Key {key} doesn't exist", Logger.LogTypeEnum.Warning);
            return;
        }

        data.Remove(key);
        if (writeToFile)
            WriteToFile();
    }

    public void WriteToFile()
    {
        List<string> lineData = new List<string>();
        if (data.Count > 0)
        {
            foreach(string key in data.Keys)
            {
                object value = data[key];
                lineData.Add($"{key}:{GetValueString(value)}");
            }
        }
        
        File.WriteAllLines(ReplaceAssetPathExt(AssetPath), lineData);
    }

    public string GetValueString(object target)
    {
        if (target is Vector2 vec2)
            return $"vec2({vec2.X}, {vec2.Y})";

        if (target is Vector3 vec3)
            return $"vec3({vec3.X}, {vec3.Y}, {vec3.Z})";


        return target.ToString();
    }

    public static object FilterValue(string value)
    {
        if (int.TryParse(value, out int intRes))
        {
            return intRes;
        }

        if (float.TryParse(value, out float flRes))
        {
            return flRes;
        }

        if (value == "true" || value == "TRUE" || value == "True")
            return true;

        if (value == "false" || value == "FALSE" || value == "False")
            return false;

        if (value.StartsWith("vec"))
        {
            string[] rawValues = value.Split("(");
            string targetValue = rawValues[1].Replace(")", "");
            if (value.StartsWith("vec2"))
            {
                string[] splitVecValue = targetValue.Split(",");
                if (float.TryParse(splitVecValue[0], out float xValue) && float.TryParse(splitVecValue[1], out float yValue))
                {
                    return new Vector2(xValue, yValue);
                }
            } else if (value.StartsWith("vec3"))
            {
                string[] splitVecValue = targetValue.Split(",");
                if (float.TryParse(splitVecValue[0], out float xValue) && float.TryParse(splitVecValue[1], out float yValue)
                                                                       && float.TryParse(splitVecValue[2], out float zValue))
                {
                    return new Vector3(xValue, yValue, zValue);
                }
            }
        }

        return value.ToString();
    }

    /// <summary>
    /// Finds the meta file relating to the asset at the path
    /// </summary>
    /// <param name="assetPath">The path of the asset</param>
    /// <returns>The meta file for the given asset, otherwise null</returns>
    public static MetaFile FindMetaFile(string assetPath)
    {
        string targetPath = ReplaceAssetPathExt(assetPath);
        if (File.Exists(targetPath))
        {
            return new MetaFile(ReadMetaData(targetPath));
        }

        return null;
    }
    

    /// <summary>
    /// Checks if there is a meta for the asset
    /// at the given asset path
    /// </summary>
    /// <param name="assetPath">Path to the asset</param>
    /// <returns>True if there is a meta file otherwise false</returns>
    public static bool HasMetaFile(string assetPath)
    {
        string targetPath = ReplaceAssetPathExt(assetPath);
        return File.Exists(targetPath);
    }

    
    /// <summary>
    /// Replaces the asset path to the predicted meta path
    /// </summary>
    /// <param name="assetPath">Path to the asset</param>
    /// <returns>The meta path</returns>
    public static string ReplaceAssetPathExt(string assetPath)
    {
        string ext = Path.GetExtension(assetPath);
        string targetPath = assetPath.Replace(ext, ".meta");
        return targetPath;
    }

    /// <summary>
    /// Reads the meta file data
    /// </summary>
    /// <param name="path">The path to the meta file</param>
    /// <returns>The meta file values</returns>
    public static Dictionary<string, object> ReadMetaData(string path)
    {
        Dictionary<string, object> data = new Dictionary<string, object>();
        if (File.Exists(path))
        {
            string[] fileLines = File.ReadAllLines(path);
            foreach(string line in fileLines)
            {
                string[] splitLine = line.Split(":");
                string key = splitLine[0];
                object value = FilterValue(splitLine[1]);
                data.Add(key, value);
            }
        }

        return data;
    }

    /// <summary>
    /// Checks if the key exist in this meta file
    /// </summary>
    /// <param name="key">The key to find</param>
    /// <returns>True if the key exist, otherwise false</returns>
    public bool HasKey(string key)
        => data.ContainsKey(key);

    /// <summary>
    /// Gets the object value of the given key
    /// </summary>
    /// <param name="key">Key to get the value of</param>
    /// <returns>Reference to the object</returns>
    public object? GetValue(string key)
        => data.ContainsKey(key) ? data[key] : null;
    
    /// <summary>
    /// Gets the value as the given type if
    /// the key exist
    /// </summary>
    /// <param name="key">The key to the property</param>
    /// <typeparam name="T">The type of property to return</typeparam>
    /// <returns>The value of the key as the given type</returns>
    public T? GetValue<T>(string key)
    {
        if (!data.ContainsKey(key))
            return default;

        object targetValue = data[key];
        if (targetValue is T result)
            return result;

        return default;
    }
}