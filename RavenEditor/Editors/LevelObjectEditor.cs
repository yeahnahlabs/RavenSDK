using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using ImGuiNET;


namespace RavenEditor;


public class LevelObjectEditor : DefaultEditor
{
    public GameObject? Target { get; private set; }
    private string targetObjectName;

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