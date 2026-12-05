using Raylib_cs;
using System.Numerics;


namespace RavenSDK;


public struct Window
{
    public enum WindowScreenState
    {
        Windowed,
        Borderless,
        Fullscreen
    }
    
    /// <summary>
    /// The current width of the window
    /// </summary>
    public int WindowWidth { get; private set; }
    
    /// <summary>
    /// The current height of the window
    /// </summary>
    public int WindowHeight { get; private set; }
    
    /// <summary>
    /// The title of the window
    /// </summary>
    public string WindowTitle { get; private set; }
    
    /// <summary>
    /// The current screen state
    /// </summary>
    public WindowScreenState WindowState { get; private set; }


    public event Action<int, int>? windowResized;
    public event Action<string> titleChanged;
    public event Action<WindowScreenState> screenStateChanged;


    public Window(int width, int height, string title, WindowScreenState windowState = WindowScreenState.Windowed)
    {
        WindowWidth = width;
        WindowHeight = height;
        WindowTitle = title;
        WindowState = windowState;
    }

    public bool CreateWindow()
    {
        if (WindowWidth <= 10 || WindowHeight <= 10)
            return false;
        
        Raylib.InitWindow(WindowWidth, WindowHeight, WindowTitle);
        EnableScreenState();
        return true;
    }

    
    /// <summary>
    /// Resizes the window to the given values
    /// </summary>
    /// <param name="width">The new width of the window</param>
    /// <param name="height">The new height of the window</param>
    public void ResizeWindow(int width, int height)
    {
        if (width == WindowWidth || height == WindowHeight)
            return;

        WindowWidth = width;
        WindowHeight = height;
        Raylib.SetWindowSize(WindowWidth, WindowHeight);
        windowResized?.Invoke(WindowWidth, WindowHeight);
    }

    
    /// <summary>
    /// Sets a new title to display on the window
    /// </summary>
    /// <param name="title">The new title of the window</param>
    public void SetTitle(string title)
    {
        if (WindowTitle == title)
            return;


        WindowTitle = title;
        Raylib.SetWindowTitle(WindowTitle);
        titleChanged?.Invoke(title);
    }


    /// <summary>
    /// Sets the new window screne state
    /// </summary>
    /// <param name="state">The target state</param>
    public void SetWindowScreenState(WindowScreenState state)
    {
        if (state == WindowState)
            return;

        DisableScreenState();
        WindowState = state;
        EnableScreenState();
        screenStateChanged?.Invoke(state);
    }

    private void EnableScreenState()
    {
        switch(WindowState)
        {
            case WindowScreenState.Borderless:
                Raylib.SetWindowState(ConfigFlags.BorderlessWindowMode);
                break;
            case WindowScreenState.Fullscreen:
                Raylib.SetWindowState(ConfigFlags.FullscreenMode);
                break;
        }
    }

    private void DisableScreenState()
    {
        switch(WindowState)
        {
            case WindowScreenState.Borderless:
                Raylib.ClearWindowState(ConfigFlags.BorderlessWindowMode);
                break;
            case WindowScreenState.Fullscreen:
                Raylib.ClearWindowState(ConfigFlags.FullscreenMode);
                break;
        }
    }
}