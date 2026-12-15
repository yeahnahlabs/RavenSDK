using System.Collections.Generic;
using System.Numerics;
using ImGuiNET;
using RavenSDK;
using RavenSDK.Levels;
using RavenSDK.GUI;

namespace RavenEditor
{
    public class LevelHierarchy : DefaultEditor, IExecutable
    {
        public static bool IsInstanceOpen { get; private set; } = false;
        private LevelManager? levelManager;
        public Level ActiveLevel { get; private set; }

        private Color disabledColor = Color.Gray;
        private Color enabledColor = Color.White;

        public override void OnGUI()
        {
            base.OnGUI();
            ImGui.Begin("Level Hierarchy");

            if (ActiveLevel != null)
            {
                GameObject[] levelObjects = ActiveLevel.LevelObjects;
                if (levelObjects.Length > 0)
                {
                    foreach(GameObject go in levelObjects)
                    {
                        Color targetClr = go.IsActive ? enabledColor : disabledColor;
                        ImGui.TextColored(new Vector4(targetClr.R, targetClr.G, targetClr.B, targetClr.A), go.Name);
                    }
                }
            }
            
            ImGui.End();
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

            IsInstanceOpen = true;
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
    }
}