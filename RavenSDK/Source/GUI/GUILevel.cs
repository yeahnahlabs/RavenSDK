using System.Collections.Generic;
using rlImGui_cs;
using RavenSDK;
using RavenSDK.Levels;


namespace RavenSDK.GUI;

public class GUILevel : Level
{
    public virtual void OnGUI()
    {
        foreach(var obj in levelObjects)
        {
            if (obj is GUIObject guiObject)
            {
                if(guiObject.IsActive)
                    guiObject.OnGUI();
            }
        }
    }
}