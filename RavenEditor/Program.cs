using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using RavenEditor.Core;
using RavenEditor.Tools.Levels;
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
            LevelManager.Instance.LoadLevel<LevelEditor>();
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