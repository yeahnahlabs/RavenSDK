using System.Collections.Generic;
using RavenSDK.Debug;
using RavenSDK;


namespace RavenSDK.Source;


public class ShaderAsset : Asset
{
    
    /// <summary>
    ///  The loaded shader to use
    /// </summary>
    public Raylib_cs.Shader Shader { get; private set; }


    public ShaderAsset(string assetPath) : base(assetPath)
    {
        if (Meta != null)
        {
            Meta.AddData("fragShader", AssetPath.Replace(".vs", ".fs"));
            Meta.AddData("vertShader", AssetPath);
        }
    }
    
    
    public override void Load()
    {
        string vertexPath = AssetPath;
        string fragmentPath = AssetPath.Replace(".vs", ".fs");
        if (!File.Exists(vertexPath))
        {
            Logger.Log(this, $"Failed to load vertex shader [{AssetFileName}]", Logger.LogTypeEnum.Error);
            return;
        }

        if (!File.Exists(fragmentPath))
        {
            Logger.Log(this, $"Failed to load fragment shader [{AssetFileName}]", Logger.LogTypeEnum.Error);
            return;
        }

        Shader = Raven.LoadShader(vertexPath, fragmentPath);
        if(!IsValid())
            Logger.Log(this, $"Failed to load shader [{AssetFileName}]", Logger.LogTypeEnum.Error);
    }
    
    
    public override void Unload()
    {
        if(IsValid())
            Raven.UnloadShader(this);
    }
    public override bool IsValid()
        => Shader.Id > 0;
}