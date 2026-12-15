using System.Collections.Generic;
using RavenSDK;
using RavenSDK.Source;
using RavenSDK.Debug;
using ImGuiNET;


namespace RavenEditor;


public class FontManager : Singleton<FontManager>
{
    private Dictionary<FontAsset, ImFontPtr> loadedFonts = new Dictionary<FontAsset, ImFontPtr>();
    
    public void Initialize()
    {
        
        
        ResourceManager rm = ResourceManager.Instance;
        if (rm != null)
        {
            List<FontAsset> fonts = rm.GetAssets<FontAsset>();
            if (fonts.Count > 0)
            {
                foreach(FontAsset font in fonts)
                    AddLoadedFont(font);
            }
            
            // Bind the event for any future assets
            rm.fontLoaded += OnFontLoaded;
        }
    }

    public bool HasFont(FontAsset font)
    {
        return loadedFonts.ContainsKey(font);
    }

    public bool HasFont(string fontName)
        => loadedFonts.Keys.Any(i => i.AssetFileName == fontName);

    public ImFontPtr? GetFont(FontAsset font)
    {
        if(loadedFonts.ContainsKey(font))
            return loadedFonts[font];

        return null;
    }
    
    /// <summary>
    /// Invoked when a new font has been loaded by the resource manager
    /// </summary>
    /// <param name="font">The font that was loaded</param>
    private void OnFontLoaded(FontAsset font)
    {
        if (!font.IsValid())
            return;
        
        AddLoadedFont(font);
    }

    private void AddLoadedFont(FontAsset font)
    {
        ImGuiIOPtr io = ImGui.GetIO();
        ImFontPtr target = io.Fonts.AddFontFromFileTTF(font.AssetPath, 32);
        loadedFonts.Add(font, target);
    }
}