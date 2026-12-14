using RavenSDK;
using ImGuiNET;


namespace RavenSDK.GUI;


public class GUIObject : GameObject, IExecutable
{
    public virtual void OnGUI()
    {
        if (ImGui.Begin("Raven SDK"))
        {
            ImGui.Text("Raven SDK Begins");
        }
        ImGui.End();
    }
}