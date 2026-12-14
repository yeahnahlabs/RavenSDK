using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using RavenSDK.Levels;
using RavenSDK.Source;
using Raylib_cs;
using rlImGui_cs;
using ImGuiNET;

namespace RavenSDK;

public class Engine : Singleton<Engine>
{

    public event Action? initialized;
    
    public event Action<float>? updating;
    public event Action<float, float>? fixedUpdating;
    public event Action<float>? lateUpdating;
    public event Action? rendering;
    public event Action drawing;
    public event Action? guiCalled;
    
    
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
    
    #region Singleton
    
    public LevelManager LvlManager { get; private set; }

    public ResourceManager resources { get; private set; }
    
    #endregion
    
    public CameraComponent RenderCamera { get; set; }
    
    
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

        LvlManager = new LevelManager();
        initialized += LvlManager.Initialize;

        resources = new ResourceManager();
        initialized += () => resources.LoadAssetsAtPath(ResourceManager.AssetsPath);
        rlImGui.Setup(true, true);
        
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

            if (RenderCamera != null)
            {
                Raylib.BeginMode3D(RenderCamera.camera);
                rendering?.Invoke();
                Raylib.EndMode3D();
            }

            drawing?.Invoke();

            rlImGui.Begin();
            guiCalled?.Invoke();
            rlImGui.End();
            
            Raylib.EndDrawing();
        }
        
        rlImGui.Shutdown();
        exiting?.Invoke();
        Raylib.CloseWindow();
    }

    protected void QuitEngine()
    {
        IsRunning = false;
    }

    public static void Quit()
    {
        Engine engine = Engine.Instance;
        if (engine != null)
            engine.QuitEngine();
    }
}