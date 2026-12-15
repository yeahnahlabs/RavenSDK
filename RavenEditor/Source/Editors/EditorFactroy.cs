using System.Collections.Generic;
using RavenEditor.Core;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Source;


namespace RavenEditor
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
    }
}