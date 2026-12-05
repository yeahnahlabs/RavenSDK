using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace RavenSDK;

public class Engine : Singleton<Engine>
{

    public event Action? initialized;
    
    public event Action<float>? updating;
    public event Action<float, float>? fixedUpdating;
    public event Action<float>? lateUpdating;
    public event Action? rendering;
    public event Action drawing;

    public event Action exiting;
    
    /// <summary>
    /// True if the engine is running
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// The clear the renderer sets in the background
    /// </summary>
    public static RavenSDK.Color ClearColor { get; set; } = Color.Black;
    
    /// <summary>
    /// Reference to the game window
    /// </summary>
    public Window GameWindow { get; private set; }
    
    
    public void Initialize(Window window)
    {
        GameWindow = window;

        Debug.Logger.infoLogged += Raven.PrintInfoMessage;
        Debug.Logger.warningLogged += Raven.PrintWarningMessage;
        Debug.Logger.errorLogged += Raven.PrintErrorMessage;
        Debug.Logger.successLogged += Raven.PrintSuccessMessage;


        if (!GameWindow.CreateWindow())
        {
            Debug.Logger.LogError($"Raven.Engine -> Failed to create the game window");
            return;
        }

        IsRunning = true;
        initialized?.Invoke();
    }

    public virtual void Execute()
    {
        while (IsRunning && !Raylib.WindowShouldClose())
        {
            updating?.Invoke(Raylib.GetFrameTime());
            
            
            // TODO: Add Fixed Step
            
            lateUpdating?.Invoke(Raylib.GetFrameTime());

            Raylib.BeginDrawing();
            Raylib.ClearBackground(ClearColor.ToRL());
            
            Raven.DrawText("Hello, World", new Vector2(300, 300), 32, Color.White);
            
            // TODO: Render

            drawing?.Invoke();
            
            Raylib.EndDrawing();
        }
    }
}