using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Debug;
using ImGuiNET;

namespace RavenSDK.Source;


public class FontAsset : Asset
{

    public readonly static float DEFAULT_PIXEL_SIZE = 14f;

    public Raylib_cs.Font LoadedFont { get; private set; }
    public ImFontPtr ImGUIFont { get; private set; }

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
        
        ImGuiIOPtr io = ImGui.GetIO();
        ImGUIFont = io.Fonts.AddFontFromFileTTF(AssetPath, DEFAULT_PIXEL_SIZE);
        rlImGui_cs.rlImGui.ReloadFonts();
    }

    public void ReloadPixelSize(float pxSize)
    {
        ImGuiIOPtr io = ImGui.GetIO();
        ImGUIFont = io.Fonts.AddFontFromFileTTF(AssetPath, pxSize);
    }
    
    public override void Unload()
    {
        if(this.IsValid())
            Raven.UnloadFont(this);
    }
    
    public override bool IsValid()
        => LoadedFont.GlyphCount > 0;
}