using System.Collections.Generic;
using System.Diagnostics;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.Levels;
using System.Numerics;


namespace RavenEditor;

public class ShapeTesting : Level
{
    public override void OnStart()
    {
        base.OnStart();
        GameObject? camera = CreateAndRegister<CameraComponent>();
        if (camera != null)
        {
            CameraComponent? cameraComp = camera.GetComponent<CameraComponent>();
            if (cameraComp != null)
            {
                cameraComp.Transform.Position = new Vector3(0f, 10f, 10f);
                cameraComp.SetAsRenderCamera();
            }
        }
    }
    
    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        
    }


    public override void OnRender()
    {
        base.OnRender();
        DebugShapes.RenderGrid(10, 1f);

        //DebugShapes.RenderPlane(Vector3.Zero, new Vector3(10f, 10f, 0f), Color.Green);
        DebugShapes.RenderCube(Vector3.Zero, Vector3.One, Color.Red);
        DebugShapes.RenderCapsule(new Vector3(1f, 0.4f, 0f), 0.2f, 0.4f, Color.Yellow);
    }
}