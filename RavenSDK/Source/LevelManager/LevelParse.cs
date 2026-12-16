using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Debug;


namespace RavenSDK.Levels
{
    public static class LevelParse
    {
        public static void ReadLevelFile(string pathToLevel)
        {
            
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
                        List<string> objectData = go.CreateObjectData();
                        if(objectData.Count > 0)
                            levelLineData.AddRange(objectData);
                    }
                }
            }
        }
    }
}