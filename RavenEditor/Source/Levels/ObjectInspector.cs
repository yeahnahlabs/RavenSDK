using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using ImGuiNET;
using RavenEditor;


namespace RavenEditor.Tools.Levels;


public class ObjectInspector : DefaultEditor, IExecutable
{

    protected GameObject target;
    
    #region Object Fields

    private string goName;
    
    #endregion
    
    public override void OnGUI()
    {
        base.OnGUI();
        if (target != null)
        {
            if (ImGui.InputText("Name", ref goName, 30))
            {
                target.Name = goName;
            }
        }

        EndEditor();
    }

    public void SetGameObject(GameObject? go)
    {
        target = go;
        goName = go != null ? go.Name : "";
    }
}