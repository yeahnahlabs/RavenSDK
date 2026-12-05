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
        engine.Initialize(new Window(1280, 720, "Raven Editor"));
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadLevel<TestLevel>();
        }
        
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
        
        public void OnDraw()
        {
            Raven.DrawText("Hello, World!", Transform, 32, Color.White);
        }
    }
}