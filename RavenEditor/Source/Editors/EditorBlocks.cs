using System.Collections.Generic;
using System.Diagnostics;
using RavenSDK;
using RavenSDK.GUI; 
using ImGuiNET;


namespace RavenEditor;


public static class EditorBlocks
{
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