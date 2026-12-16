using System.Collections.Generic;
using System.Numerics;
using ImGuiNET;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.Levels;
using RavenSDK.GUI;

namespace RavenEditor.Tools.Levels;

public class LevelHierarchy : DefaultEditor, IExecutable
{
    public static bool IsInstanceOpen { get; private set; } = false;
    private LevelManager? levelManager;
    public Level ActiveLevel { get; private set; }

    private Color disabledColor = Color.Gray;
    private Color enabledColor = Color.White;

    private List<EditorBlocks.MenuData> menuData;

    private ObjectInspector? inspector;

    public override void OnGUI()
    {
        base.OnGUI(ImGuiWindowFlags.MenuBar);

        if (ActiveLevel != null)
        {
            
            EditorBlocks.BuildMenuBar(EditorName, menuData);
            
            GameObject[] levelObjects = ActiveLevel.LevelObjects;
            if (levelObjects.Length > 0)
            {
                foreach(GameObject go in levelObjects)
                {
                    Color targetClr = go.IsActive ? enabledColor : disabledColor;
                    //ImGui.TextColored(new Vector4(targetClr.R, targetClr.G, targetClr.B, targetClr.A), go.Name);
                    EditorBlocks.BuildButton(go.Name, () => OnObjectSelected(go));
                }
            }
        }
        else
        {
            if (levelManager != null)
                ActiveLevel = levelManager.FocusedLevel;
        }
        
        EndEditor();
    }

    public override void Initialize()
    {
        base.Initialize();
        levelManager = LevelManager.Instance;
        if (levelManager != null)
        {
            levelManager.levelLoaded += OnLevelLoaded;
            levelManager.levelUnloaded += OnLevelUnloaded;
        }

        ConstructMenuBar();

        IsInstanceOpen = true;
    }

    public override void OnStart()
    {
        base.OnStart();
        if (LevelOwner != null)
        {
            inspector = LevelOwner.FindFirstObjectAs<ObjectInspector>();
        }
    }

    private void ConstructMenuBar()
    {
        menuData = new List<EditorBlocks.MenuData>()
        {
            new EditorBlocks.MenuData
            {
                MenuName = "Add",
                menuItems = new List<EditorBlocks.MenuItemData>
                {
                    new EditorBlocks.MenuItemData("Add Game Object", () =>
                    {
                        if (ActiveLevel != null)
                        {
                            ActiveLevel.CreateAndRegister();
                        }
                    }),
                    new EditorBlocks.MenuItemData("Add Script", () =>
                    {
                        Logger.Log("Adding script", Logger.LogTypeEnum.Info);
                    })
                }
            },
            new EditorBlocks.MenuData
            {
                MenuName = "Shapes",
                menuItems = new List<EditorBlocks.MenuItemData>
                {
                    new EditorBlocks.MenuItemData("Add Cube", () => {}),
                    new EditorBlocks.MenuItemData("Add Sphere", () => {}),
                    new EditorBlocks.MenuItemData("Add Capsule", () => {}),
                    new EditorBlocks.MenuItemData("Add Cylinder", () => {}),

                }
            },
            new EditorBlocks.MenuData
            {
                MenuName = "Edit",
                menuItems = new List<EditorBlocks.MenuItemData>
                {
                    new EditorBlocks.MenuItemData("Destory Game Object", () =>
                    {
                        Logger.Log("Destorying Game Object", Logger.LogTypeEnum.Info);
                    })
                }
            }
        };
    }

    public void OnDestroy()
    {
        if (levelManager != null)
        {
            levelManager.levelLoaded -= OnLevelLoaded;
            levelManager.levelUnloaded -= OnLevelUnloaded;
        }

        IsInstanceOpen = false;
    }

    public void SetActiveLevel(Level level)
    {
        ActiveLevel = level;
    }


    private void OnLevelLoaded(Level level)
    {
        ActiveLevel = level;
    }

    private void OnLevelUnloaded(Level level)
    {
        if (ActiveLevel == level)
            ActiveLevel = null;
    }

    public void OnObjectSelected(GameObject go)
    {
        if (inspector == null)
        {
            inspector = EditorFactory.CreateObjectInspector() as ObjectInspector;
            LevelOwner.RegisterGameObject(inspector);
        }
        
        if(inspector != null)
            inspector.SetGameObject(go);
    }
}
