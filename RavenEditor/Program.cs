using System.Collections.Generic;
using RavenSDK;


namespace RavenEditor;


public static class Program
{
    public static void Main(string[] args)
    {
        Engine engine = new Engine();
        engine.Initialize(new Window(1280, 720, "Raven Editor"));
        engine.Execute();
    }
}