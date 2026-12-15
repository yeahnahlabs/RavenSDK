using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using ImGuiNET;
using RavenSDK.Levels;


namespace RavenEditor;


public class LevelObjectEditor : DefaultEditor
{
    public GameObject? Target { get; private set; }
    private string targetObjectName;
   // public Level ActiveLevel { get; private set; }

    public override void OnGUI()
    {
        base.OnGUI();
        if (ImGui.Begin(Target != null ? Target.Name : "NULL"))
        {
            
        }

        ImGui.End();
    }

    public void SetLevelObject(GameObject obj)
    {
        Target = obj;
    }
}