using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Levels;


namespace RavenEditor.Core;


public class CoreEditorGroup : GUILevel
{
    public override void OnStart()
    {
        base.OnStart();
        CreateGUIObject<TopToolbar>();
    }

    public T CreateGUIObject<T>() where T : GUIObject, new()
    {
        T target = new T();
        RegisterGameObject(target);
        return target;
    }
}