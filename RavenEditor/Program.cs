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
            CreateAndRegister<TestComponent>();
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

        public void OnUpdate(float deltaTime)
        {
            Logger.Log(this, "Test Component Is Updating", Logger.LogTypeEnum.Info);
        }

        public void OnDraw()
        {
            Raven.DrawText("Hello, World!", new Vector2(100, 100), 32, Color.White);
        }
    }
}