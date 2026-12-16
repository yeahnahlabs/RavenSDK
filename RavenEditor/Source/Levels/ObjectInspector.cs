using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using ImGuiNET;
using RavenEditor;


namespace RavenEditor.Tools.Levels;


public class ObjectInspector : DefaultEditor, IExecutable
{

    protected GameObject target;

    private List<EditorBlocks.MenuData> menuData = new List<EditorBlocks.MenuData>();
    
    #region Object Fields

    private string goName;
    
    #endregion

    public override void Initialize()
    {
        base.Initialize();
        menuData = new List<EditorBlocks.MenuData>
        {
            new EditorBlocks.MenuData
            {
                MenuName = "Edit",
                menuItems = new List<EditorBlocks.MenuItemData>
                {
                    new EditorBlocks.MenuItemData("Add Component", () =>
                    {
                    }),
                    //new EditorBlocks.MenuItemData("Add Component", () => {}),
                }
            }
        };
    }

    public override void OnGUI()
    {
        base.OnGUI(ImGuiWindowFlags.MenuBar);

        EditorBlocks.BuildMenuBar(EditorName, menuData);
        
        if (target != null)
        {
            if (ImGui.InputText("Name", ref goName, 32))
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