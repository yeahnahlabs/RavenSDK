using Raylib_cs;
using System.Numerics;

using Color = RavenSDK.Color;

namespace RavenSDK;

public static class Raven
{
    /// <summary>
    /// Draws text in the default font
    /// </summary>
    /// <param name="text">Text to draw</param>
    /// <param name="position">position to draw the texture at</param>
    /// <param name="fontSize">The size of the font</param>
    /// <param name="color">The color of the text to draw</param>
    public static void DrawText(string text, Vector2 position, int fontSize, Color color)
    {
        Raylib.DrawText(text, (int)position.X, (int)position.Y, fontSize, color.ToRL());
    }

    public static void DrawText(string text, TransformComponent transform, int fontSize, Color color)
    {
        Raylib.DrawText(text, (int)transform.Position.X, (int)transform.Position.Y, fontSize, color.ToRL());
    }

    
    
    #region Console

    public static void PrintInfoMessage(string message)
    {
        ResetConsoleColor();
        Console.WriteLine(message);
    }

    public static void PrintWarningMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.WriteLine(message);
        ResetConsoleColor();
    }

    public static void PrintErrorMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.WriteLine(message);
        ResetConsoleColor();
    }

    public static void PrintSuccessMessage(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.WriteLine(message);
        ResetConsoleColor();
    }


    public static void ResetConsoleColor()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.Black;
    }
    
    #endregion
}