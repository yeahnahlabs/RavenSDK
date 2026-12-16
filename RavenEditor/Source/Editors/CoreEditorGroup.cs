using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Levels;
using RavenEditor.Tools;


namespace RavenEditor.Core;


public class CoreEditorGroup : GUILevel
{
    public override void OnStart()
    {
        base.OnStart();
        
        GameObject toolbar = EditorFactory.CreateTopNav();
        RegisterGameObject(toolbar);

        GameObject hierarchy = EditorFactory.CreateLevelHierarchy();
        RegisterGameObject(hierarchy);
    }
}