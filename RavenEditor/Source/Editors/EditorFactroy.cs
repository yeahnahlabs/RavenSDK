using System.Collections.Generic;
using RavenEditor.Core;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Source;
using RavenEditor.Tools.Levels;


namespace RavenEditor.Tools
{
    public static class EditorFactory
    {
        public static GameObject CreateTopNav()
        {
            TopToolbar toolbar = new TopToolbar();
            toolbar.DefaultFont = ResourceManager.Instance.GetFont(DefaultEditor.DEFAULT_FONT_NAME);
            return toolbar;
        }

        public static GameObject CreateLevelHierarchy()
        {
            LevelHierarchy hierarchy = new LevelHierarchy();
            hierarchy.EditorName = "Hierarchy";
            return hierarchy;
        }

        public static GameObject CreateObjectInspector()
        {
            ObjectInspector inspector = new ObjectInspector();
            inspector.EditorName = "Inspector";
            return inspector;
        }
    }
}