using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.Levels;


namespace RavenEditor;


public static class Program
{
    public static void Main(string[] args)
    {
        Engine engine = new Engine();
        // Background clears to this by default
        Engine.ClearColor = new Color(46, 46, 46, 1);           
        
        // Initialize the engine
        engine.Initialize(new Window(1280, 720, "Raven Editor"));
        
        // Load the level manager
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadLevel<TestLevel>();
        }
        
        // Start running the engine
        engine.Execute();
    }

    public class TestLevel : Level, IExecutable
    {
        public void Initialize()
        {
        }
        public override void OnStart()
        {
            base.OnStart();
            GameObject result = CreateAndRegister<TestComponent>();
            if (result != null)
            {
                TestComponent? testComp = result.GetComponent<TestComponent>();
                if (testComp != null)
                    testComp.Transform.Position = new Vector3(600, 600, 0);
            }

            GameObject camera = CreateAndRegister<CameraComponent>();
            if (camera != null)
            {
                CameraComponent? camComponent = camera.GetComponent<CameraComponent>();
                if (camComponent != null)
                    camComponent.SetAsRenderCamera();

                camera.Transform.Position = new Vector3(0f, 10f, 10f);
            }
        }
        
        
        public override void OnUpdate(float deltaTime)
        {
            base.OnUpdate(deltaTime);
        }

        public override void OnDraw()
        {
            base.OnDraw();
        }
    }

    public class TestComponent : Component, IExecutable
    {
        public void OnRender()
        {
            DebugShapes.RenderGrid(10, 1f);
            DebugShapes.RenderCubeWithWires(Vector3.Zero, Vector3.One, Color.Purple, Color.DarkPurple);
        }
    }
}