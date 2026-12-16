using System.Collections.Generic;
using ImGuiNET;
using RavenSDK;
using RavenSDK.GUI;
using RavenSDK.Source;



namespace RavenEditor;

public class DefaultEditor : GUIObject
{
    /// <summary>
    /// The name of the default editor font
    /// </summary>
    public readonly static string DEFAULT_FONT_NAME = "Roboto_SemiCondensed-SemiBold";
    
    /// <summary>
    /// Reference to the loaded default font
    /// </summary>
    public FontAsset DefaultFont { get; private set; }
    
    /// <summary>
    /// The name of the editor
    /// </summary>
    public string EditorName { get; set; }

    public override void Initialize()
    {
        base.Initialize();
    }

    public override void OnGUI()
    {
        OnGUI(ImGuiWindowFlags.None);
    }

    public virtual void OnGUI(ImGuiWindowFlags flags)
    {
        ValidateFont();
        ImGui.Begin(EditorName, flags);
        if (DefaultFont != null)
            ImGui.PushFont(DefaultFont.ImGUIFont);
    }


    private void ValidateFont()
    {
        if (DefaultFont == null)
        {
            ResourceManager rm = ResourceManager.Instance;
            DefaultFont = rm.GetFont(DEFAULT_FONT_NAME);
        }
    }

    protected void EndEditor()
    {
        if (DefaultFont != null)
            ImGui.PopFont();

        ImGui.End();
    }
}