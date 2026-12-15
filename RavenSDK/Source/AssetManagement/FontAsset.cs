using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Debug;


namespace RavenSDK.Source;


public class FontAsset : Asset
{

    public Raylib_cs.Font LoadedFont { get; private set; }

    public FontAsset(string path) : base(path)
    {
    }
    public override void Load()
    {
        LoadedFont = Raven.LoadFont(AssetPath);
        if (!this.IsValid())
        {
            Logger.Log(this, "Failed to load FontAsset", Logger.LogTypeEnum.Error);
        }
    }
    public override void Unload()
    {
        if(this.IsValid())
            Raven.UnloadFont(this);
    }
    
    public override bool IsValid()
        => LoadedFont.GlyphCount > 0;
}