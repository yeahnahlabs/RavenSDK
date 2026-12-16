using System.Collections.Generic;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Levels;
using ImGuiNET;
using System.Numerics;
using RavenSDK.Debug;


namespace RavenEditor.Tools.Levels;


public class LevelEditor : Level, IExecutable
{
    
    public virtual void Initialize()
    {
        GameObject camera = CreateAndRegister<CameraComponent>("Game Camera");
        if (camera != null)
        {
            CameraComponent? camComponent = camera.GetComponent<CameraComponent>();
            if (camComponent != null)
                camComponent.SetAsRenderCamera();

            camera.Transform.Position = new Vector3(0f, 10f, 10f);
        }
    }

    public override void OnRender()
    {
        base.OnRender();
        
        DebugShapes.RenderGrid(100, 1);
    }
}