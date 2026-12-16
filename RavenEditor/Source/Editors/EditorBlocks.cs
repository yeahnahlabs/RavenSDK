using System.Collections.Generic;
using System.Diagnostics;
using RavenSDK;
using RavenSDK.GUI; 
using ImGuiNET;
using System.Numerics;

namespace RavenEditor;


public static class EditorBlocks
{
    public readonly static float PANEL_PADDING_LEFT = 20f;
    public readonly static float PANEL_PADDING_DOWN = 30f;
    public struct MenuItemData
    {
        public string MenuItem { get; set; }
        public event Action menuItemSelected;

        public MenuItemData(string menuItemName, Action selected)
        {
            MenuItem = menuItemName;
            menuItemSelected = selected;
        }

        public void InvokeSelected()
        {
            menuItemSelected?.Invoke();
        }
    }

    public struct MenuData
    {
        public string MenuName;
        public List<MenuItemData> menuItems;
        
    }


    /// <summary>
    /// Builds a button
    /// </summary>
    /// <param name="label"></param>
    /// <param name="selected"></param>
    public static void BuildButton(string label, Action selected)
    {
        float windowWidth = ImGui.GetWindowWidth();
        if (ImGui.Button(label, new Vector2(windowWidth - PANEL_PADDING_LEFT, 0)))
        {
            selected?.Invoke();
        }
    }

    /// <summary>
    /// Builds the button to the given size
    /// </summary>
    /// <param name="label">The label of the button</param>
    /// <param name="size">The size of the button</param>
    /// <param name="selected">The action to perform when the button is selected</param>
    /// <param name="applyLeftOffset">True to apply padding to the button</param>
    public static void BuildButton(string label, Vector2 size, Action selected, bool applyLeftOffset = true)
    {
        if (applyLeftOffset)
        {
            size = new Vector2
            {
                X = size.X - PANEL_PADDING_LEFT,
                Y = size.Y
            };
        }

        if (ImGui.Button(label, size))
        {
            selected?.Invoke();
        }
    }

    /// <summary>
    /// Builds a menu bar from the given data
    /// !!== YOU MUST HAVE ImGui.BeginMenuBar(..., ImGui.WindowFlags.Menu
    /// </summary>
    /// <param name="menuData"></param>
    public static void BuildMenuBar(string id, List<MenuData> menuData)
    {


        if (ImGui.BeginMenuBar())
        {
            foreach(MenuData menu in menuData)
            {
                if (ImGui.BeginMenu(menu.MenuName))
                {

                    foreach(MenuItemData item in menu.menuItems)
                    {
                        if (ImGui.MenuItem(item.MenuItem))
                        {
                            item.InvokeSelected();
                        }
                    }
                
                
                    ImGui.EndMenu();
                }
            }
        
            ImGui.EndMenuBar();
        }

    }
}