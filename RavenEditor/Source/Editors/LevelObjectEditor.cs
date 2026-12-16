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
        if (Target != null)
        {
            if (ImGui.InputText("Name", ref targetObjectName, 32))
            {
                
            }
        }
        
        
        EndEditor();
    }

    public void SetLevelObject(GameObject obj)
    {
        Target = obj;
        targetObjectName = Target.Name;
    }
}