using System.Collections.Generic;
using RavenSDK;
using ImGuiNET;
using RavenSDK.Debug;
using RavenSDK.GUI;
using RavenSDK.Levels;
using RavenSDK.Source;
using RavenEditor.Tools.Levels;


namespace RavenEditor.Core;


public class TopToolbar : GUIObject
{
    public FontAsset DefaultFont { get; set; }


    public override void Initialize()
    {
        base.Initialize();
        DefaultFont = ResourceManager.Instance.GetAsset<FontAsset>("Roboto-Regular");
        if(DefaultFont == null)
            Logger.Log(this, "Failed to locate the defaUlt font", Logger.LogTypeEnum.Warning);
    }

    public override void OnGUI()
    {
        base.OnGUI();

        //ImGui.Begin("Toolbar", ImGuiWindowFlags.MenuBar);

        if (DefaultFont != null)
        {
            ImGui.PushFont(DefaultFont.ImGUIFont);
        }
        
        if (ImGui.BeginMainMenuBar())
        {
            if (ImGui.BeginMenu("File"))
            {
                if (ImGui.MenuItem("New Level"))
                {
                    
                }

                if (ImGui.MenuItem("Save Level"))
                {
                    
                }

                if (ImGui.MenuItem("Load Level"))
                {
                    
                }

                if (ImGui.MenuItem("Preferences"))
                {
                    
                }

                if (ImGui.MenuItem("Editor Settings"))
                {
                    
                }

                if (ImGui.MenuItem("Exit"))
                {
                    Engine.Quit();
                }

                ImGui.EndMenu();
            }
            if (ImGui.BeginMenu("Windows"))
            {
                if (ImGui.MenuItem("Hierarchy"))
                {
                    if (!LevelHierarchy.IsInstanceOpen)
                    {
                        LevelManager lm = LevelManager.Instance;
                        if (lm != null)
                        {
                            CoreEditorGroup? coreEditor = lm.GetLevel<CoreEditorGroup>();
                            if (coreEditor != null)
                            {
                                LevelHierarchy hierarchyOb = new LevelHierarchy();
                                hierarchyOb.SetActiveLevel(lm.FocusedLevel);
                            }
                        }
                    }
                }

                if (ImGui.MenuItem("Asset Browser"))
                {
                    
                }

                if (ImGui.MenuItem("Material Editor"))
                {
                    
                }

                ImGui.EndMenu();
            }
            if (ImGui.BeginMenu("Assets"))
            {
                if (ImGui.MenuItem("Import Asset"))
                {
                    
                }

                if (ImGui.MenuItem("Reimport Asset"))
                {
                    
                }

                ImGui.EndMenu();
            }
            if (ImGui.BeginMenu("Scripting"))
            {
                if (ImGui.MenuItem("New C# Script"))
                {
                    
                }

                if (ImGui.MenuItem("New Styx Script"))
                {
                    
                }

                if (ImGui.MenuItem("New Shader"))
                {
                    
                }

                if (ImGui.MenuItem("Compile Scripts"))
                {
                    
                }

                ImGui.EndMenu();
            }
            
            ImGui.EndMainMenuBar();
        }

        if (DefaultFont != null)
        {
            ImGui.PopFont();
        }
        //ImGui.End();
    }
}