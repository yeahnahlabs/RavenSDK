using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.RML;


namespace RavenSDK.Levels;

public static class LevelParse
{
    public readonly static string GAMEOBJECT_DEF = "#GameObject";
    public static Level? ReadLevelFile(string pathToLevel)
    {
        if (!File.Exists(pathToLevel))
        {
            List<List<string>> objectData = new List<List<string>>();
            string[] fileData = File.ReadAllLines(pathToLevel);
            if (fileData.Length > 0)
            {
                bool isCreatingObjectData = false;
                List<string> thisObjectData = new List<string>();
                for (int i = 0; i < fileData.Length; ++i)
                {
                    if (isCreatingObjectData && fileData[i] == GAMEOBJECT_DEF)
                    {
                        objectData.AddRange(thisObjectData.ToList());
                        thisObjectData.Clear();
                    } else if (isCreatingObjectData && fileData[i] != GAMEOBJECT_DEF)
                    {
                        thisObjectData.Add(fileData[i]); 
                    }
                }

                if (isCreatingObjectData && thisObjectData.Count > 0)
                {
                    objectData.AddRange(thisObjectData.ToList());
                    thisObjectData.Clear();
                }
            }
        }

        return null;
    }

    public static void WriteLevelFile(Level target, string dir, string levelName)
    {
        List<string> levelLineData = new List<string>();
        GameObject[] objectList = target.LevelObjects;
        if (objectList.Length > 0)
        {
            for (int i = 0; i < objectList.Length; ++i)
            {
                GameObject go = objectList[i];
                if (go != null)
                {
                    levelLineData.Add(GAMEOBJECT_DEF);
                    Assembly asm =  Assembly.GetExecutingAssembly();
                    List<PropertyInfo> props = new List<PropertyInfo>();
                    List<MethodInfo> methods = new List<MethodInfo>();
                    
                    go.GetType().GetProperties(BindingFlags.Public |  BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    foreach(PropertyInfo prop in props)
                    {
                        ExportAttribute attr = prop.GetCustomAttribute<ExportAttribute>();
                        if (attr != null)
                        {
                            string label = string.IsNullOrEmpty(attr.Label) ? prop.Name : attr.Label;
                            object? value = prop.GetValue(go);
                            string line = RavenMarkupLang.BuildRMLProperty(label, value);
                            levelLineData.Add(line);
                        }
                    }
                }
            }
        }
    }

    public static bool ApplyParseValue(GameObject target, string label, object? value)
    {
        Assembly exe = Assembly.GetExecutingAssembly();
        List<PropertyInfo> props = target.GetType().GetProperties().Where(i => i.GetCustomAttribute<ExportAttribute>() != null).ToList();
        foreach(PropertyInfo prop in props)
        {
            ExportAttribute? attr = prop.GetCustomAttribute<ExportAttribute>();
            if (attr != null)
            {
                if (string.IsNullOrEmpty(attr.Label))
                {
                    if (prop.Name == label && prop.GetType() == value.GetType())
                    {
                        prop.SetValue(target, value, null);
                    }
                }
                else
                {
                    if (attr.Label == label && prop.GetType() == value.GetType())
                    {
                        prop.SetValue(target, value, null);
                    }
                }
            }
            
        }
    }
}