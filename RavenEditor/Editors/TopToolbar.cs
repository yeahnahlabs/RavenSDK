using System.Collections.Generic;
using RavenSDK;
using ImGuiNET;
using RavenSDK.GUI;
using RavenSDK.Levels;


namespace RavenEditor.Core;


public class TopToolbar : GUIObject
{
    public override void OnGUI()
    {
        base.OnGUI();

        //ImGui.Begin("Toolbar", ImGuiWindowFlags.MenuBar);
        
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
        
        
        //ImGui.End();
    }
}