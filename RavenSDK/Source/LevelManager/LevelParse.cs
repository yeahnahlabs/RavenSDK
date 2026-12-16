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
    public static void ReadLevelFile(string pathToLevel)
    {
        if (!File.Exists(pathToLevel))
        {
            string[] fileData = File.ReadAllLines(pathToLevel);
            if (fileData.Length > 0)
            {
                for (var i = 0; i < fileData.Length; ++i)
                {

                }
            }
        }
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
}