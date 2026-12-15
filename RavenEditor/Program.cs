using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using RavenEditor.Core;
using RavenSDK;
using RavenSDK.Debug;
using RavenSDK.GUI;
using RavenSDK.Levels;
using RavenSDK.Source;
using Component = RavenSDK.Component;


namespace RavenEditor;


public static class Program
{
    public static void Main(string[] args)
    {
        Engine engine = new Engine();
        
        // Manage the fonts
        //FontManager fontManager = new FontManager();
        //engine.initialized += fontManager.Initialize;
        // Background clears to this by default
        Engine.ClearColor = new Color(46, 46, 46, 1);           
        //Engine.ClearColor = Color.RayWhite;
        // Initialize the engine
        engine.Initialize(new Window(1280, 720, "Raven Editor"));
        
        // Load the level manager
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadLevel<ShapeTesting>();
            //LevelManager.Instance.LoadLevel<TestGUI>();
            LevelManager.Instance.LoadLevel<CoreEditorGroup>();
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
            GameObject camera = CreateAndRegister<CameraComponent>();
            if (camera != null)
            {
                CameraComponent? camComponent = camera.GetComponent<CameraComponent>();
                if (camComponent != null)
                    camComponent.SetAsRenderCamera();

                camera.Transform.Position = new Vector3(0f, 10f, 10f);
            }

            CreateTestMesh();
        }

        private GameObject? CreateTestMesh()
        {
            MeshAsset asset = ResourceManager.Instance.GetAsset<MeshAsset>("Male");
            if (asset != null)
            {
                GameObject meshObj = CreateAndRegister<MeshRenderer>();
                if (meshObj != null)
                {
                    MeshRenderer renderer = meshObj.GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        renderer.Mesh = asset;
                    }
                }

                return meshObj;
            }

            return null;
        }
        
        
        public override void OnUpdate(float deltaTime)
        {
            base.OnUpdate(deltaTime);
        }

        public override void OnRender()
        {
            DebugShapes.RenderGrid(10, 1f);
            base.OnRender();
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

    public class TestGUI : GUILevel
    {
        public override void OnStart()
        {
            base.OnStart();
            GUIObject guiObject = new GUIObject();
            RegisterGameObject(guiObject);

            GUIObject top = new TopToolbar();
            RegisterGameObject(top);
        }
    }
}