using Raylib_cs;
using System.Numerics;
using System.IO;
using RavenSDK.Debug;
using RavenSDK.Source;
using Color = RavenSDK.Color;

namespace RavenSDK;

public static class Raven
{
    
    #region Text Methods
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
    
    #endregion
    
    
    #region Meshes

    public static void RenderMesh(MeshAsset meshAsset, Vector3 position, Vector3 rotationAxis, float rotationAngle, Vector3 scale, Color tint)
    {
        if (meshAsset == null || meshAsset.IsValid())
        {
             Logger.Log($"Raven.RenderMesh -> Failed to render. Check the mesh has loaded", Logger.LogTypeEnum.Warning);
             return;
        }
        
        
        Raylib.DrawModelEx(meshAsset.ModelAsset, position, rotationAxis, rotationAngle, scale, tint.ToRL());
    }

    public static void RenderMesh(MeshAsset meshAsset, TransformComponent transform, Color tint)
    {
        if (meshAsset == null || !meshAsset.IsValid())
        {
            Logger.Log($"Raven.RenderMesh -> Failed to render. Check the mesh has loaded", Logger.LogTypeEnum.Warning);
            return;
        }
        
        Raylib.DrawModelEx(meshAsset.ModelAsset, transform.Position, transform.RotationAxis, transform.RotationAngle, transform.Scale, tint.ToRL());
    }
    
    #endregion
    
    #region Asset Loading

    /// <summary>
    /// Loads the font at the given path
    /// </summary>
    /// <param name="path">Path to the font</param>
    /// <returns>The raylib font asset</returns>
    public static Font LoadFont(string path)
    {
        try
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return default;

            Raylib_cs.Font font = Raylib.LoadFont(path);
            if (font.GlyphCount == 0)
            {
                Logger.Log("Raven", $"Failed to load font at path [{path}]", Logger.LogTypeEnum.Error);
                return default;
            }

            return font;
        } catch(System.Exception e)
        {
            Logger.Log("Raven", e.Message, Logger.LogTypeEnum.Error);
        }

        return default;
    }

    
    /// <summary>
    /// Unloads a loaded font asset
    /// </summary>
    /// <param name="fontAsset">Asset to unload</param>
    public static void UnloadFont(RavenSDK.Source.FontAsset fontAsset)
    {
        if(fontAsset.IsValid())
            Raylib.UnloadFont(fontAsset.LoadedFont);
    }

    /// <summary>
    /// Loads the model at the given path
    /// </summary>
    /// <param name="path">Path to the model</param>
    /// <returns>They loaded raylib model</returns>
    public static Model LoadModel(string path)
    {
        try
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
                return default;

            Model target = Raylib_cs.Raylib.LoadModel(path);
            if (target.MeshCount == 0)
            {
                Logger.Log("Raven", $"Failed to locate mesh at path [{path}]", Logger.LogTypeEnum.Error);
                return default;
            }


            return target;
        } catch(System.Exception e)
        {
            Logger.Log("Raven", e.Message, Logger.LogTypeEnum.Error);
        }

        return default;
    }

    public static void UnloadMesh(RavenSDK.Source.MeshAsset meshAsset)
    {
        if(meshAsset != null && meshAsset.IsValid())
            Raylib_cs.Raylib.UnloadModel(meshAsset.ModelAsset);
    }
    
    #endregion
    
    #region Shaders

    public static Raylib_cs.Shader LoadShader(string vertexPath, string fragmentPath)
    {
        return Raylib.LoadShader(vertexPath, fragmentPath);
    }

    public static void UnloadShader(ShaderAsset shaderAsset)
    {
        if(shaderAsset != null && shaderAsset.IsValid())
            Raylib.UnloadShader(shaderAsset.Shader);
    }
    
    #endregion
    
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